Imports System.IO.Ports
Imports System.Text
Imports System.Threading
Imports MySql.Data.MySqlClient


Module PrinterModule

    ' ==========================
    ' ESC/POS Commands
    ' ==========================
    Private Const ESC As Char = Chr(27)
    Private Const GS As Char = Chr(29)

    Private Function CMD_INIT() As String
        Return ESC & "@"
    End Function

    Private Function CMD_ALIGN_CENTER() As String
        Return ESC & "a" & Chr(1)
    End Function

    Private Function CMD_ALIGN_LEFT() As String
        Return ESC & "a" & Chr(0)
    End Function

    Private Function CMD_BOLD_ON() As String
        Return ESC & "E" & Chr(1)
    End Function

    Private Function CMD_BOLD_OFF() As String
        Return ESC & "E" & Chr(0)
    End Function

    Private Function CMD_SIZE_NORMAL() As String
        Return GS & "!" & Chr(0)
    End Function

    Private Function CMD_SIZE_DOUBLE() As String
        Return GS & "!" & Chr(17) ' Double width & height
    End Function

    Private Function CMD_CUT() As String
        Return GS & "V" & Chr(66) & Chr(0) ' Partial cut
    End Function

    Private Function CMD_FEED(lines As Integer) As String
        Return ESC & "d" & Chr(lines)
    End Function

    ' ==========================
    ' Auto-detect Bluetooth COM Port
    ' ==========================
    Private Function AutoDetectPort() As String
        Dim ports() As String = SerialPort.GetPortNames()
        For Each portName In ports
            Dim testPort As SerialPort = Nothing
            Try
                testPort = New SerialPort(portName, 9600, Parity.None, 8, StopBits.One)
                testPort.Encoding = Encoding.GetEncoding("Windows-1252")
                testPort.Open()
                Thread.Sleep(50)
                testPort.Write(CMD_INIT())
                testPort.Close()
                Return portName
            Catch
                ' Ignore
            Finally
                If testPort IsNot Nothing AndAlso testPort.IsOpen Then
                    testPort.Close()
                    testPort.Dispose()
                End If
            End Try
        Next
        Return ""
    End Function

    ' ==========================
    ' Print Receipt via Bluetooth (Customer + Kitchen)
    ' ==========================
    Public Sub PrintReceiptBluetooth(ByVal queueNumber As String, ByVal cashier As String,
                                     ByVal dt As DateTime, ByVal dgv As DataGridView,
                                     ByVal total As Decimal, ByVal cash As Decimal,
                                     ByVal change As Decimal, ByVal vat As Decimal,
                                     ByVal orderType As String,
                                     Optional ByVal comPort As String = "")
        Dim printerPort As SerialPort = Nothing

        Try
            ' Auto-detect COM port if not specified
            If String.IsNullOrEmpty(comPort) Then
                comPort = AutoDetectPort()
                If String.IsNullOrEmpty(comPort) Then
                    Throw New Exception("No Bluetooth printer detected.")
                End If
            End If

            ' Open printer port
            printerPort = New SerialPort(comPort, 9600, Parity.None, 8, StopBits.One)
            printerPort.Encoding = Encoding.GetEncoding("Windows-1252")
            printerPort.WriteTimeout = 5000
            printerPort.ReadTimeout = 5000
            printerPort.Open()
            Thread.Sleep(50)

            ' Initialize printer
            printerPort.Write(CMD_INIT())

            ' ==========================
            ' CUSTOMER COPY
            ' ==========================
            printerPort.Write(CMD_ALIGN_CENTER())

            ' Queue number big & bold
            printerPort.Write(CMD_SIZE_DOUBLE())
            printerPort.Write(CMD_BOLD_ON())
            printerPort.WriteLine("Queue #: " & queueNumber)
            printerPort.Write(CMD_BOLD_OFF())
            printerPort.Write(CMD_SIZE_NORMAL())

            ' Restaurant name slightly bigger
            printerPort.Write(CMD_BOLD_ON())
            printerPort.WriteLine("CHICKENATICS")
            printerPort.Write(CMD_BOLD_OFF())

            ' Address
            printerPort.WriteLine("#12 San Jose Drive, Barangay")
            printerPort.WriteLine("Poblacion, Alaminos City")
            printerPort.WriteLine("Pangasinan")
            printerPort.WriteLine(vbLf)

            ' Receipt Info
            printerPort.Write(CMD_ALIGN_LEFT())
            Dim cashierFullName As String = GetCashierFullName(cashier) ' cashier = username
            printerPort.WriteLine("Cashier: " & cashierFullName)
            printerPort.WriteLine("Order Type: " & orderType)
            printerPort.WriteLine("Contact #: 0920 713 4426")
            printerPort.WriteLine(vbLf)
            printerPort.WriteLine("Date: " & dt.ToString("yyyy-MM-dd HH:mm:ss"))
            printerPort.WriteLine("--------------------------------")

            ' Table header
            printerPort.Write(CMD_BOLD_ON())
            Dim headerLine As String = "Item".PadRight(16) & "Qty".PadRight(3) & "Price".PadRight(7) & "Total"
            printerPort.WriteLine(headerLine)
            printerPort.Write(CMD_BOLD_OFF())
            printerPort.WriteLine("--------------------------------")

            ' Items
            For Each row As DataGridViewRow In dgv.Rows
                If Not row.IsNewRow AndAlso row.Cells("product_name").Value IsNot Nothing Then
                    Dim productName As String = row.Cells("product_name").Value.ToString().Trim()
                    Dim qty As Integer = Convert.ToInt32(row.Cells("quantity").Value)
                    Dim price As Decimal = Convert.ToDecimal(row.Cells("price").Value)
                    Dim subtotal As Decimal = Convert.ToDecimal(row.Cells("subtotal").Value)

                    ' Truncate long names
                    If productName.Length > 16 Then productName = productName.Substring(0, 15) & "."

                    Dim itemLine As String = productName.PadRight(16) & qty.ToString().PadRight(3) &
                                             price.ToString("F2").PadRight(7) & subtotal.ToString("F2")
                    printerPort.WriteLine(itemLine)
                End If
            Next

            ' Totals
            printerPort.WriteLine("--------------------------------")
            printerPort.Write(CMD_BOLD_ON())
            printerPort.WriteLine("Subtotal:        " & (total - vat).ToString("F2").PadLeft(13))
            printerPort.WriteLine("VAT (12%):       " & vat.ToString("F2").PadLeft(13))
            printerPort.WriteLine("TOTAL:           " & total.ToString("F2").PadLeft(13))
            printerPort.Write(CMD_BOLD_OFF())
            printerPort.WriteLine("Cash:            " & cash.ToString("F2").PadLeft(13))
            printerPort.WriteLine("Change:          " & change.ToString("F2").PadLeft(13))
            printerPort.WriteLine("--------------------------------")

            ' Footer
            printerPort.Write(CMD_ALIGN_CENTER())
            printerPort.WriteLine("Thank you for ordering!")
            printerPort.WriteLine("Please come again!")
            printerPort.WriteLine(vbLf & vbLf)

            ' Feed & Cut
            printerPort.Write(CMD_FEED(3))
            printerPort.Write(CMD_CUT())

            ' ==========================
            ' WAIT 8 SECONDS BEFORE KITCHEN COPY
            ' ==========================
            Thread.Sleep(5000)

            ' ==========================
            ' KITCHEN COPY
            ' ==========================
            printerPort.Write(CMD_ALIGN_CENTER())
            printerPort.WriteLine("================================")
            printerPort.WriteLine("CHICKENATICS")
            printerPort.WriteLine("KITCHEN COPY")
            printerPort.WriteLine("================================")
            printerPort.Write(CMD_ALIGN_LEFT())
            printerPort.WriteLine("Queue #: " & queueNumber)
            printerPort.WriteLine("Type: " & orderType)
            printerPort.WriteLine("--------------------------------")
            printerPort.WriteLine("Qty Item")
            printerPort.WriteLine("--------------------------------")

            ' Items (bold)
            For Each row As DataGridViewRow In dgv.Rows
                If Not row.IsNewRow AndAlso row.Cells("product_name").Value IsNot Nothing Then
                    Dim itemName As String = row.Cells("product_name").Value.ToString().ToUpper()
                    Dim qty As Integer = Convert.ToInt32(row.Cells("quantity").Value)

                    printerPort.Write(CMD_BOLD_ON())
                    printerPort.WriteLine(String.Format("{0,-3} {1}", qty, itemName))
                    printerPort.Write(CMD_BOLD_OFF())
                End If
            Next

            printerPort.WriteLine("--------------------------------")
            printerPort.WriteLine("Date: " & dt.ToString("yyyy-MM-dd HH:mm:ss"))
            printerPort.WriteLine("Cashier: " & cashierFullName)
            printerPort.WriteLine("--------------------------------")
            printerPort.WriteLine(CenterText("END OF KITCHEN COPY"))
            printerPort.WriteLine(vbLf & vbLf & vbLf)

            printerPort.Write(CMD_FEED(3))
            printerPort.Write(CMD_CUT())

        Catch ex As Exception
            MessageBox.Show("Printing failed: " & ex.Message, "Printing Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If printerPort IsNot Nothing AndAlso printerPort.IsOpen Then
                printerPort.Close()
                printerPort.Dispose()
            End If
        End Try
    End Sub

    ' ==========================
    ' Helper Functions
    ' ==========================
    Public Function GetAvailablePorts() As String()
        Return SerialPort.GetPortNames()
    End Function

    Public Function TestPrinterConnection(ByVal comPort As String) As Boolean
        Dim testPort As SerialPort = Nothing
        Try
            testPort = New SerialPort(comPort, 9600, Parity.None, 8, StopBits.One)
            testPort.Open()
            Thread.Sleep(100)
            testPort.Write(CMD_INIT())
            testPort.Close()
            Return True
        Catch
            Return False
        Finally
            If testPort IsNot Nothing AndAlso testPort.IsOpen Then
                testPort.Close()
                testPort.Dispose()
            End If
        End Try
    End Function


  Private Function GetCashierFullName(ByVal username As String) As String
        Dim fullName As String = username
        Dim connString As String = "server=localhost;user id=root;password=;database=db_chickenatics"

        Using conn As New MySqlConnection(connString)
            conn.Open()
            Using cmd As New MySqlCommand("SELECT fname, lname FROM tbl_users WHERE username=@username", conn)
                cmd.Parameters.AddWithValue("@username", username)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim fname As String = reader("fname").ToString()
                        Dim lname As String = reader("lname").ToString()
                        fullName = fname & " " & lname
                    End If
                End Using
            End Using
        End Using

        Return fullName
    End Function



    Private Function CenterText(text As String, Optional width As Integer = 32) As String
        If text.Length >= width Then Return text
        Dim leftPadding As Integer = (width - text.Length) \ 2
        Return Space(leftPadding) & text
    End Function

End Module
