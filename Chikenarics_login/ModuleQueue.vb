Imports MySql.Data.MySqlClient

' This module handles queue number generation for orders
Public Module ModuleQueue
    ' Holds the last generated queue number
    Public queueNumber As Integer = 0

    ' Random number generator
    Private random As New Random()

    ' Function to generate a unique random 4-digit queue number
    Public Function GenerateQueueNumber() As Integer
        Dim conn As New MySqlConnection("server=localhost;user id=root;password=;database=db_chickenatics;")
        Dim unique As Boolean = False
        Dim newQueue As Integer = 0

        While Not unique
            ' Generate a random 4-digit number (1000–9999)
            newQueue = random.Next(1000, 9999)

            Try
                conn.Open()

                ' Check if this queue number already exists in Waiting orders
                Dim checkQuery As String = "SELECT COUNT(*) FROM tbl_orders WHERE queue_number=@q AND status='Waiting'"
                Dim cmd As New MySqlCommand(checkQuery, conn)
                cmd.Parameters.AddWithValue("@q", newQueue)

                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                ' If not found, mark as unique
                If count = 0 Then
                    unique = True
                End If
            Catch ex As Exception
                MessageBox.Show("Error generating queue: " & ex.Message)
                Return 0
            Finally
                conn.Close()
            End Try
        End While

        ' Save queue number globally
        queueNumber = newQueue
        Return newQueue
    End Function
End Module
