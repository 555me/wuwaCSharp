namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoAttrPreviewDelta
{
	int PropertyId { get; set; }

	string ValueStr { get; set; }

	int? LockValue { get; set; }
}
