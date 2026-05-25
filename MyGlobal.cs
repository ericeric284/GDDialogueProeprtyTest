using Godot;

public partial class MyGlobal : Node
{
	private ReproChildNode reproChildNode;

	public override void _Ready()
	{
		reproChildNode = GenerateReproChildNode();
	}

	private ReproChildNode GenerateReproChildNode()
	{
		var node = new ReproChildNode();
		node.Name = "ReproChildNode";
		AddChild(node);
		return node;
	}

	public ReproChildNode GetReproChildNode()
	{
		return reproChildNode;
	}
}
