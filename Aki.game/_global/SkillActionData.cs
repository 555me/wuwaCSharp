using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Utils;

public class SkillActionData
{
	public ESkillAction Action;

	public string[] BulletRowNames = Array.Empty<string>();

	public bool[] SummonChild = Array.Empty<bool>();

	public long[] BuffId = Array.Empty<long>();

	public int[] StackCount = Array.Empty<int>();

	public int SkillId;

	public bool IsHardLock;

	public int LockOnConfigId;

	public ESkillTargetPriority SkillTargetPriority = ESkillTargetPriority.系统设置;

	public bool ShowTarget = true;

	public bool GlobalTarget;

	public Formula? Formula;

	public bool UsesInstigator;

	public long[] ReduceSkillId = Array.Empty<long>();

	public ESkillCdReduceType[] CdResetType = Array.Empty<ESkillCdReduceType>();

	public float[] DecreaseRatio = Array.Empty<float>();

	public float[] DecreaseMagnitude = Array.Empty<float>();
}
