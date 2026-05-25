using DialogueManagerRuntime;
using Godot;
using System;

public partial class TestScene : Node3D
{
	[Export(PropertyHint.File,"*.dialogue")]
	public Resource DialogueResource;
	
	public override void _Ready()
	{
		DialogueManager.ShowExampleDialogueBalloon(DialogueResource);
	}
}
