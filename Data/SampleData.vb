Option Strict On

Imports NetMirrorWinForms.Models

Namespace Data
    Public NotInheritable Class SampleData
        Private Sub New()
        End Sub

        Public Shared Function GetMovies() As List(Of Movie)
            Dim movies As New List(Of Movie)()
            Dim genres As String() = {"Action", "Drama", "Sci-Fi", "Comedy", "Thriller", "Horror"}
            Dim platforms As String() = {"Netflix", "Disney+", "Prime Video"}

            For i As Integer = 1 To 60
                Dim m As New Movie() With {
                    .Id = i,
                    .Title = If(i Mod 7 = 0, "The Great Escape " & i, "Original Title " & i),
                    .Year = 2020 + (i Mod 6),
                    .Rating = 7.2 + (i Mod 3) * 0.8,
                    .Duration = If(i Mod 5 = 0, "1 Season", "2h 15m"),
                    .Category = genres(i Mod genres.Length),
                    .IsSeries = (i Mod 5 = 0),
                    .TrendingRank = If(i <= 10, i, 0),
                    .Platform = platforms(i Mod platforms.Length),
                    .Description = "Experience the best of " & platforms(i Mod platforms.Length) & ". A story of performance and native UI controls in a cross-platform world.",
                    .Cast = New List(Of String) From {"Lead Actor", "Supporting One", "Sidekick"},
                    .SimilarIds = New List(Of Integer) From {((i + 2) Mod 60) + 1, ((i + 5) Mod 60) + 1}
                }

                If m.IsSeries Then
                    For j As Integer = 1 To 8
                        m.Episodes.Add(New Episode() With {
                            .EpisodeNumber = j,
                            .Title = "The Beginning of the End",
                            .Duration = "45m",
                            .Description = "The stakes are raised as the team discovers a hidden truth that changes everything they thought they knew."
                        })
                    Next
                End If

                m.Genres.Add(m.Category)
                If i Mod 2 = 0 Then m.Genres.Add("Premium")

                movies.Add(m)
            Next
            Return movies
        End Function
    End Class
End Namespace