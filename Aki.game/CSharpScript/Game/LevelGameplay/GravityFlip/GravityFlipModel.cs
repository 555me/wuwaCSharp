using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.GravityFlip;

[Model(0)]
public class GravityFlipModel : ModelBase
{
	public Entity? GravityFlipEntity;

	public SceneItemGravityFlipComponent? GravityFlipComp;

	public GravityFlipType CacheCorrectDirection = (GravityFlipType)1;

	public EGravityDirection CurrentGravityDirection;

	public List<EGravityDirection> ValidGravityDirections = new List<EGravityDirection>();

	public Action<int>? ViewCallBackCache;

	private static GravityFlipModel? _Instance;

	public long GravityFlipEntityCreatureDataId
	{
		get
		{
			Entity? gravityFlipEntity = GravityFlipEntity;
			return ((gravityFlipEntity == null) ? ((long?)null) : gravityFlipEntity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId()).GetValueOrDefault();
		}
	}

	public GravityFlipType CurGravityFlipType
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return ConvertGravityDirectionToProtoType(CurrentGravityDirection);
		}
	}

	public EGravityDirection TargetDirection
	{
		get
		{
			Entity? gravityFlipEntity = GravityFlipEntity;
			BaseTagComponent baseTagComponent = ((gravityFlipEntity != null) ? gravityFlipEntity.GetComponent<BaseTagComponent>() : null);
			if (baseTagComponent == null)
			{
				return EGravityDirection.None;
			}
			if (baseTagComponent.GetTagCount(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.重力机关.重力方向提示"]) != 1)
			{
				return EGravityDirection.None;
			}
			if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.重力机关.重力方向提示.上"]))
			{
				return EGravityDirection.Up;
			}
			if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.重力机关.重力方向提示.下"]))
			{
				return EGravityDirection.Down;
			}
			if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.重力机关.重力方向提示.左"]))
			{
				return EGravityDirection.Left;
			}
			if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.重力机关.重力方向提示.右"]))
			{
				return EGravityDirection.Right;
			}
			return EGravityDirection.None;
		}
	}

	public static GravityFlipModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public void InitGravityFlipParams(SceneItemGravityFlipComponent gravityFlipComp)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected I4, but got Unknown
		GravityFlipComp = gravityFlipComp;
		GravityFlipEntity = ((EntityComponent)gravityFlipComp).Entity;
		ValidGravityDirections.Clear();
		CurrentGravityDirection = gravityFlipComp.CurGravityDirection;
		List<IGravityFlipConfig> gravityFlipDirection = gravityFlipComp.GetGravityFlipDirection();
		if (gravityFlipDirection == null || gravityFlipDirection.Count <= 0)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ((EntityComponent)gravityFlipComp).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)32, "[GravityFlipModel] 未找到重力方向配置", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		foreach (IGravityFlipConfig item in gravityFlipDirection)
		{
			EGravityFlipType type = item.Type;
			switch (type - 1)
			{
			case 0:
				ValidGravityDirections.Add(EGravityDirection.Up);
				break;
			case 1:
				ValidGravityDirections.Add(EGravityDirection.Down);
				break;
			case 2:
				ValidGravityDirections.Add(EGravityDirection.Left);
				break;
			case 3:
				ValidGravityDirections.Add(EGravityDirection.Right);
				break;
			}
		}
		GravityFlipComp.OnEnterInteract();
	}

	public bool NeedChangeGravity()
	{
		return GravityFlipComp.CurGravityDirection != CurrentGravityDirection;
	}

	private GravityFlipType ConvertGravityDirectionToProtoType(EGravityDirection direction)
	{
		return direction switch
		{
			EGravityDirection.Up => (GravityFlipType)0, 
			EGravityDirection.Down => (GravityFlipType)1, 
			EGravityDirection.Left => (GravityFlipType)2, 
			EGravityDirection.Right => (GravityFlipType)3, 
			_ => (GravityFlipType)1, 
		};
	}

	protected override bool OnChangeMode()
	{
		SceneItemGravityFlipComponent? gravityFlipComp = GravityFlipComp;
		if (gravityFlipComp == null || !gravityFlipComp.IsInteracting)
		{
			return true;
		}
		GravityFlipViewOpenParam param = new GravityFlipViewOpenParam
		{
			SelectCallback = ViewCallBackCache
		};
		UiManager.Instance.OpenView(EUiViewName.GravityFlipView, param);
		return true;
	}

	public static GravityFlipModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new GravityFlipModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GravityFlipModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public GravityFlipModel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
