namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public readonly struct StarMatch(int ownerUid, int starIndex, int satisfierUid)
{
	public readonly int OwnerUid = ownerUid;

	public readonly int StarIndex = starIndex;

	public readonly int SatisfierUid = satisfierUid;
}
