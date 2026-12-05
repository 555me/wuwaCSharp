using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public interface IPinballAttributeDetailItemData
{
	bool IsBgShow { get; set; }

	PinballPropertyIndex AttributeConfig { get; set; }

	int AttributeValue { get; set; }

	bool IsExpanded { get; set; }
}
