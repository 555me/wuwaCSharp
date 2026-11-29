using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Jigsaw;

public class SceneItemJigsawItemComponent : EntityComponent
{
	[StaticVariableRuleIgnore]
	private static readonly int[] sinValue = new int[4] { 0, 1, 0, -1 };

	[StaticVariableRuleIgnore]
	private static readonly int[] cosValue = new int[4] { 1, 0, -1, 0 };

	public JigsawItem? Config;

	public CreatureDataComponent? CreatureDataComp;

	private SceneItemActorComponent? ActorComp;

	private SceneItemMultiInteractionActorComponent? MultiActorComp;

	private LevelTagComponent? TagComp;

	public int Direction;

	private readonly List<JigsawIndex> ActivatedBlock = new List<JigsawIndex>();

	private JigsawIndex? CenterIndex;

	private JigsawIndex? PutDownIndexInternal;

	private SceneItemJigsawBaseComponent? PutDownBaseInternal;

	private Number SelfRotation = Number.op_Implicit(0);

	public JigsawIndex PutDownIndex
	{
		get
		{
			return PutDownIndexInternal;
		}
		set
		{
			PutDownIndexInternal = value;
		}
	}

	public SceneItemJigsawBaseComponent PutDownBase
	{
		get
		{
			return PutDownBaseInternal;
		}
		set
		{
			PutDownBaseInternal = value;
		}
	}

	public Number Rotation
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return SelfRotation;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			SelfRotation = value;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemJigsawItemComponent>();
		JigsawItem config = (JigsawItem)((param is JigsawItem) ? param : null);
		Config = config;
		IFillType fillCfg = Config.FillCfg;
		IDirectionFill val = (IDirectionFill)(object)((fillCfg is IDirectionFill) ? fillCfg : null);
		IFillType fillCfg2 = Config.FillCfg;
		IFixedFill val2 = (IFixedFill)(object)((fillCfg2 is IFixedFill) ? fillCfg2 : null);
		EFillType type = Config.FillCfg.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				if (val.W)
				{
					Direction |= 2;
				}
				if (val.S)
				{
					Direction |= 4;
				}
				if (val.A)
				{
					Direction |= 8;
				}
				if (val.D)
				{
					Direction |= 16;
				}
				JigsawIndex jigsawIndex = new JigsawIndex(0, 0);
				ActivatedBlock.Add(jigsawIndex);
				CenterIndex = jigsawIndex;
			}
		}
		else
		{
			IPieceIndex centre = val2.Centre;
			CenterIndex = new JigsawIndex(centre.RowIndex, centre.ColumnIndex);
			foreach (IJigsawPiece piece in val2.Config.Pieces)
			{
				if ((int)piece.InitState == 1)
				{
					ActivatedBlock.Add(new JigsawIndex(((IPieceBase)piece).Index.RowIndex, ((IPieceBase)piece).Index.ColumnIndex));
				}
			}
		}
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		MultiActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemMultiInteractionActorComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		TagComp?.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.被控物被锁定中"], OnGameplayTagChanged);
		TagComp?.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.底座中.正确"], OnGameplayTagChanged);
		TagComp?.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.底座中.错误"], OnGameplayTagChanged);
		return true;
	}

	private void OnGameplayTagChanged(int tagId, bool tagExist)
	{
		int num = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.被控物被锁定中"];
		int num2 = GameplayTagDefine.EGameplayTagId["关卡.Common.属性.底座中.正确"];
		int num3 = GameplayTagDefine.EGameplayTagId["关卡.Common.属性.底座中.错误"];
		bool num4 = TagComp.HasTag(num2) || TagComp.HasTag(num3);
		bool flag = TagComp.HasTag(num);
		int tags = (num4 ? GameplayTagDefine.EGameplayTagId["关卡.Common.表现.控物拼图.已匹配锁定"] : GameplayTagDefine.EGameplayTagId["关卡.Common.表现.控物拼图.未匹配锁定"]);
		if ((tagId == num) & tagExist)
		{
			foreach (JigsawIndex item in ActivatedBlock)
			{
				MultiActorComp.AddTagsByIndex(item, tagId);
				MultiActorComp.AddTagsByIndex(item, tags);
			}
		}
		if ((tagId == num2 || tagId == num3) && !tagExist && flag)
		{
			foreach (JigsawIndex item2 in ActivatedBlock)
			{
				MultiActorComp.RemoveTagsByIndex(item2, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.控物拼图.已匹配锁定"]);
			}
		}
		if (tagId != num)
		{
			return;
		}
		foreach (JigsawIndex item3 in ActivatedBlock)
		{
			MultiActorComp.RemoveTagsByIndex(item3, tagId);
			MultiActorComp.RemoveTagsByIndex(item3, tags);
		}
	}

	protected override bool OnEnd()
	{
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.被控物被锁定中"], OnGameplayTagChanged);
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.底座中.正确"], OnGameplayTagChanged);
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.底座中.错误"], OnGameplayTagChanged);
		return true;
	}

	protected override void OnActivate()
	{
		GenDynamicBlock();
	}

	private void GenDynamicBlock()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		IFillType fillCfg = Config.FillCfg;
		IFixedFill val = (IFixedFill)(object)((fillCfg is IFixedFill) ? fillCfg : null);
		if (val == null || (int)((IFillType)val).Type != 0)
		{
			return;
		}
		int? modelId = val.ModelId;
		if (modelId.HasValue && modelId.GetValueOrDefault() != 0)
		{
			List<JigsawIndex> list = new List<JigsawIndex>();
			foreach (JigsawIndex item in ActivatedBlock)
			{
				list.Add(item);
			}
			MultiActorComp.InitGenerateInfo(val.ModelId.Value.ToString(), list, (JigsawIndex index) => Vector.Create((IVector)(object)GetBlockLocationByIndex(index)));
		}
		else
		{
			MultiActorComp.SetIsFinish(value: true);
		}
	}

	public JigsawIndex GetCenterIndex()
	{
		return CenterIndex;
	}

	public List<JigsawIndex> GetActiveBlockOffset(int? rotation = null)
	{
		List<JigsawIndex> list = new List<JigsawIndex>();
		foreach (JigsawIndex item in ActivatedBlock)
		{
			list.Add(GetRotatedIndex(new JigsawIndex(item.Row - CenterIndex.Row, item.Col - CenterIndex.Col), rotation));
		}
		return list;
	}

	public void RotateSelf()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SelfRotation += Number.op_Implicit(90);
	}

	private JigsawIndex GetRotatedIndex(JigsawIndex index, int? rotation = null)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		int num = (rotation ?? Number.op_Implicit(SelfRotation)) / 90 % sinValue.Length;
		int row = index.Row * cosValue[num] - index.Col * sinValue[num];
		int col = index.Row * sinValue[num] + index.Col * cosValue[num];
		return new JigsawIndex(row, col);
	}

	public Vector? GetBlockLocationByIndex(JigsawIndex index)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		IFillType fillCfg = Config.FillCfg;
		IFixedFill val = (IFixedFill)(object)((fillCfg is IFixedFill) ? fillCfg : null);
		Nullable val2 = ((val != null) ? new Nullable(((IFillType)val).Type) : ((Nullable)null));
		if (val2.HasValue && (int)val2.GetValueOrDefault() == 0)
		{
			if (index.Row >= val.Config.Row || index.Col >= val.Config.Column)
			{
				return null;
			}
			JigsawIndex? centerIndex = CenterIndex;
			int num = centerIndex.Row - index.Row;
			int num2 = centerIndex.Col - index.Col;
			int size = val.Config.Size;
			Vector2D val3 = Vector2D.Create((double)size, (double)size).MultiplyEqual(Vector2D.Create((double)num, (double)num2));
			FVectorDouble val4 = new FVectorDouble(val3.X, 0.0 - val3.Y, 0.0);
			Vector val5 = Vector.Create(0.0, 0.0, 0.0);
			FTransformDouble actorTransform = ActorComp.ActorTransform;
			FVectorDouble val6 = actorTransform.TransformPosition(ref val4);
			val5.FromUeVector(ref val6);
			return val5;
		}
		return ActorComp.ActorLocationProxy;
	}

	public void OnPutDownToBase(SceneItemJigsawBaseComponent baseComp)
	{
		PutDownBaseInternal = baseComp;
		foreach (JigsawIndex item in ActivatedBlock)
		{
			JigsawIndex rotatedIndex = GetRotatedIndex(new JigsawIndex(item.Row - CenterIndex.Row, item.Col - CenterIndex.Col));
			rotatedIndex.Row += PutDownIndex.Row;
			rotatedIndex.Col += PutDownIndex.Col;
			switch (baseComp.GetBlockStateByIndex(rotatedIndex))
			{
			case EJigsawSocketState.Correct:
				MultiActorComp.AddTagsByIndex(item, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.物件.正确位放置"]);
				break;
			case EJigsawSocketState.Active:
				MultiActorComp.AddTagsByIndex(item, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.物件.错误位放置"]);
				break;
			}
		}
	}

	public void OnPickUpFormBase(SceneItemJigsawBaseComponent baseComp)
	{
		PutDownBaseInternal = null;
		foreach (JigsawIndex item in ActivatedBlock)
		{
			JigsawIndex rotatedIndex = GetRotatedIndex(new JigsawIndex(item.Row - CenterIndex.Row, item.Col - CenterIndex.Col));
			rotatedIndex.Row += PutDownIndex.Row;
			rotatedIndex.Col += PutDownIndex.Col;
			switch (baseComp.GetBlockStateByIndex(rotatedIndex))
			{
			case EJigsawSocketState.Correct:
				MultiActorComp.RemoveTagsByIndex(item, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.物件.正确位放置"]);
				break;
			case EJigsawSocketState.Active:
				MultiActorComp.RemoveTagsByIndex(item, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.物件.错误位放置"]);
				break;
			}
		}
	}

	public void OnFinish()
	{
		foreach (JigsawIndex item in ActivatedBlock)
		{
			MultiActorComp.AddTagsByIndex(item, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.物件.完成"]);
		}
	}

	public (bool, Vector, JigsawIndex)? GetNextMoveTargetOnHit(Vector direction)
	{
		SceneItemJigsawBaseComponent putDownBase = PutDownBase;
		if (putDownBase == null || !((EntityComponent)putDownBase).Valid)
		{
			return null;
		}
		JigsawIndex nextPosByDirection = PutDownBase.GetNextPosByDirection(PutDownIndex, direction, ((EntityComponent)this).Entity);
		return (nextPosByDirection.GetKey() != PutDownIndex.GetKey(), PutDownBase.GetBlockLocationByIndex(nextPosByDirection), nextPosByDirection);
	}

	public void OnMove(JigsawIndex targetIndex)
	{
		PutDownBase.OnItemMove(this, targetIndex);
	}

	public void RemoveMagnetTipsTag()
	{
		PutDownBase.RemoveMagnetTipsTag(PutDownIndex);
	}

	public List<Vector> GetAllActivatedBlockPos()
	{
		List<Vector> list = new List<Vector>();
		foreach (JigsawIndex item in ActivatedBlock)
		{
			Vector blockLocationByIndex = GetBlockLocationByIndex(item);
			if (blockLocationByIndex != null)
			{
				list.Add(Vector.Create((IVector)(object)blockLocationByIndex));
			}
		}
		return list;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemJigsawItemComponent sceneItemJigsawItemComponent = (SceneItemJigsawItemComponent)(object)componentTemplate;
		if (sceneItemJigsawItemComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (sceneItemJigsawItemComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (sceneItemJigsawItemComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemJigsawItemComponent.MultiActorComp == null)
		{
			MultiActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MultiActorComp), "MultiActorComp"))
		{
			return false;
		}
		if (sceneItemJigsawItemComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		Direction = sceneItemJigsawItemComponent.Direction;
		if (sceneItemJigsawItemComponent.ActivatedBlock != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActivatedBlock), "ActivatedBlock"))
		{
			return false;
		}
		if (sceneItemJigsawItemComponent.CenterIndex == null)
		{
			CenterIndex = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CenterIndex), "CenterIndex"))
		{
			return false;
		}
		if (sceneItemJigsawItemComponent.PutDownIndexInternal == null)
		{
			PutDownIndexInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PutDownIndexInternal), "PutDownIndexInternal"))
		{
			return false;
		}
		if (sceneItemJigsawItemComponent.PutDownBaseInternal == null)
		{
			PutDownBaseInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PutDownBaseInternal), "PutDownBaseInternal"))
		{
			return false;
		}
		SelfRotation = sceneItemJigsawItemComponent.SelfRotation;
		return true;
	}

	public SceneItemJigsawItemComponent()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
	}
}
