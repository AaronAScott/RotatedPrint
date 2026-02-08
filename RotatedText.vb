

'**********************************************************

' Class definition for RotatedText class.
' Programmer: Aaron Scott
' Copyright 2025 Sirius Software All Rights Reserved

' This software is made available under a "Do Anything You Want" License.

'**********************************************************
Public Class RotatedText
		Public Property Text As String
		Public Property Font As Font
		Public Property Angle As Single
		Public Property Origin As Point
		Public Property TextColor As Color = Color.Black
		Public Sub New(_text As String, _font As Font, _angle As Single, _origin As Point)
			Text = _text
			Font = _font
			Angle = _angle
			Origin = _origin
		End Sub
		Public Sub Print(g As Graphics)
			g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
			g.TranslateTransform(Origin.X, Origin.Y)
			g.RotateTransform(Angle)
			g.DrawString(Text, Font, New SolidBrush(TextColor), 0, 0)
			g.ResetTransform()
		End Sub
	End Class


