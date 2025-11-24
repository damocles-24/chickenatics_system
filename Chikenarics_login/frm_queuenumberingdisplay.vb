Imports MySql.Data.MySqlClient
Imports System.Drawing
Imports System.Timers

Public Class frm_queuenumberingdisplay

    Private connString As String = "server=localhost;userid=root;password=;database=db_chickenatics"
    Private WithEvents refreshTimer As New Timer(5000) ' Refresh every 5 seconds

    Private Sub frm_queuenumberingdisplay_Load(sender As Object, e As EventArgs) Handles MyBase.Load



        SetupPanels()
        LoadQueues()
        refreshTimer.Start()
    End Sub



    ' ==========================
    ' Setup FlowLayoutPanels with big header labels
    ' ==========================
    Private Sub SetupPanels()
        flp_waitingqueue.Controls.Clear()
        flp_completedqueue.Controls.Clear()

        ' Waiting Queue Header
        Dim lblWaitingHeader As New Label With {
            .Text = "WAITING QUEUE",
            .Font = New Font("Segoe UI", 20, FontStyle.Bold),
            .ForeColor = Color.DarkBlue,
            .AutoSize = False,
            .Width = flp_waitingqueue.Width - 20,
            .Height = 50,
            .TextAlign = ContentAlignment.MiddleCenter
        }
        flp_waitingqueue.Controls.Add(lblWaitingHeader)

        ' Completed Queue Header
        Dim lblCompletedHeader As New Label With {
            .Text = "COMPLETED QUEUE",
            .Font = New Font("Segoe UI", 20, FontStyle.Bold),
            .ForeColor = Color.DarkGreen,
            .AutoSize = False,
            .Width = flp_completedqueue.Width - 20,
            .Height = 50,
            .TextAlign = ContentAlignment.MiddleCenter
        }
        flp_completedqueue.Controls.Add(lblCompletedHeader)
    End Sub

    ' ==========================
    ' Auto-refresh timer
    ' ==========================
    Private Sub refreshTimer_Elapsed(sender As Object, e As ElapsedEventArgs) Handles refreshTimer.Elapsed
        Me.Invoke(Sub()
                      LoadQueues()
                  End Sub)
    End Sub

    ' ==========================
    ' Load queue numbers from database
    ' ==========================
    Public Sub LoadQueues()
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()

                ' ----- Waiting Queue -----
                While flp_waitingqueue.Controls.Count > 1
                    flp_waitingqueue.Controls.RemoveAt(1)
                End While

                Using cmd As New MySqlCommand("SELECT queue_number FROM tbl_queue WHERE status='Waiting' ORDER BY created_at ASC", conn)
                    Using rdr As MySqlDataReader = cmd.ExecuteReader()
                        While rdr.Read()
                            Dim lbl As New Label With {
                                .Text = rdr("queue_number").ToString(),
                                .Width = 120,
                                .Height = 80,
                                .TextAlign = ContentAlignment.MiddleCenter,
                                .Font = New Font("Segoe UI", 24, FontStyle.Bold),
                                .BackColor = Color.LightBlue,
                                .Margin = New Padding(10)
                            }
                            flp_waitingqueue.Controls.Add(lbl)
                        End While
                    End Using
                End Using

                ' ----- Completed Queue -----
                While flp_completedqueue.Controls.Count > 1
                    flp_completedqueue.Controls.RemoveAt(1)
                End While

                Using cmd As New MySqlCommand("SELECT queue_number FROM tbl_queue WHERE status='Completed' ORDER BY created_at ASC", conn)
                    Using rdr As MySqlDataReader = cmd.ExecuteReader()
                        While rdr.Read()
                            Dim lbl As New Label With {
                                .Text = rdr("queue_number").ToString(),
                                .Width = 120,
                                .Height = 80,
                                .TextAlign = ContentAlignment.MiddleCenter,
                                .Font = New Font("Arial", 24, FontStyle.Bold),
                                .BackColor = Color.LightGreen,
                                .Margin = New Padding(10)
                            }
                            flp_completedqueue.Controls.Add(lbl)
                        End While
                    End Using
                End Using

            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading queues: " & ex.Message)
        End Try
    End Sub

End Class
