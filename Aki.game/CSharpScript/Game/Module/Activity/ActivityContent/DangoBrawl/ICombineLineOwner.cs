using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public interface ICombineLineOwner
{
	int GetOwnerUid();

	int GetOwnerConfigId();

	UUIItem? GetOwnerRootItem();

	void NotifyAsPartner(int requesterUid, bool show);

	void RefreshLineAngles();
}
