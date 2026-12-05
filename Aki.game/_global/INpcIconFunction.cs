using UnrealEngine;

public interface INpcIconFunction
{
	Vector GetSelfLocation();

	UPrimitiveComponent? GetAttachToMeshComponent();

	string GetAttachToSocketName();

	void GetAttachToLocation(Vector outVec);

	double GetAddOffsetZ();

	bool IsShowNameInfo();

	bool IsShowPlayerInfo();

	bool IsShowQuestInfo();

	float GetDialogWorldScale3D();

	bool CanTick(float deltaTime);

	bool IsInHeadItemShowRange(double disSquared, double maxShowRangeDisSquared, double minShowRangeDisSquared);

	bool TryGetHeadStateFollowData(HeadStateFollowData outData);
}
