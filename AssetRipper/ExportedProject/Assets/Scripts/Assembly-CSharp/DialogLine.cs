using UnityEngine;

internal struct DialogLine
{
	public string speaker;

	public string dialog;

	public Color color;

	public DialogLine(string speaker, string dialog, Color color)
	{
		this.speaker = speaker;
		this.dialog = dialog;
		this.color = color;
	}
}
