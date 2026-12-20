using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.RollBlock;

public class RollBlockGameplayInfo
{
	public int GroupId;

	public int Difficulty;

	public int TotalDifficulty;

	public bool IsMainController;

	public List<long> EntityIds = new List<long>();

	public List<long> InitVisibleEntityIds = new List<long>();

	public Vector Forward;

	public Vector Right;

	public List<RbBaseComponent> RollBlockEntities = new List<RbBaseComponent>();

	public Vector TmpVec;

	public Rotator TmpRot;

	public int HasTipActorNum;

	public int Width;

	public int Height;

	public List<RbGridDirection> AvailableInputs = new List<RbGridDirection>();

	public Dictionary<string, List<RbBaseComponent>> IndexedEntityMap = new Dictionary<string, List<RbBaseComponent>>();

	public int ShowTipsInputCount;

	public bool ShowedTips;

	public bool MultiBlock;

	public int? CameraTag;

	public ERollBlockInitState InitState;

	public RollBlockGameplayInfo(RollBlockGamePlayPbInfo info)
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		GroupId = info.GroupId;
		Difficulty = info.Difficulty;
		TotalDifficulty = info.TotalDifficultyCount;
		IsMainController = info.IsMainControl;
		EntityIds = new List<long>();
		if (info.InitInvisibleEntityIds != null)
		{
			foreach (long initInvisibleEntityId in info.InitInvisibleEntityIds)
			{
				EntityIds.Add(initInvisibleEntityId);
			}
		}
		if (info.InitVisibleEntityIds != null)
		{
			foreach (long initVisibleEntityId in info.InitVisibleEntityIds)
			{
				InitVisibleEntityIds.Add(initVisibleEntityId);
			}
		}
		Width = info.GridSizeX;
		Height = info.GridSizeY;
		ShowTipsInputCount = info.ShowHintErrorInputCount;
		CameraTag = info.SubCameraTag;
		foreach (RbInput availableInput in info.AvailableInputs)
		{
			RbRollInput roll = availableInput.Roll;
			if (roll != null)
			{
				_ = roll.Direction;
				if (true)
				{
					AvailableInputs.Add(availableInput.Roll.Direction);
				}
			}
		}
		if (info.Rotation != null)
		{
			TmpRot = Rotator.Create(info.Rotation.Y, info.Rotation.Z, info.Rotation.X);
			FRotator val = TmpRot.ToUeRotator();
			FQuat val2 = new FQuat(ref val);
			Forward = Vector.Create((IVector)(object)val2.GetRightVector());
			Forward.Normalize(9.99999993922529E-09);
			Forward.MultiplyEqual(-1.0);
			val = TmpRot.ToUeRotator();
			val2 = new FQuat(ref val);
			Right = Vector.Create((IVector)(object)val2.GetForwardVector());
			Right.Normalize(9.99999993922529E-09);
			Vector position = info.Position;
			double num = ((position != null) ? position.X : 0f);
			Vector position2 = info.Position;
			double num2 = ((position2 != null) ? position2.Y : 0f);
			Vector position3 = info.Position;
			TmpVec = Vector.Create(num, num2, (double)((position3 != null) ? position3.Z : 0f));
			Log.Instance.Info((ELogModule)307, (ELogAuthor)32, "[RollBlockGameplayInfo] 玩法中心位置", new ReadOnlySpan<(string, object)>(("Loc", (object)TmpVec)));
		}
	}
}
