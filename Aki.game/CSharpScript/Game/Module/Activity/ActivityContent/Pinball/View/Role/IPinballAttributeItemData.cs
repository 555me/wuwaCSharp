using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public interface IPinballAttributeItemData
{
	bool IsBgShow { get; set; }

	PinballPropertyIndex AttributeConfig { get; set; }

	int AttributeValue { get; set; }
}
