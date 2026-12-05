using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Components;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharMaterialController : CharRenderBase
{
	public CharMaterialContainer? MaterialContainer;

	public CharExtraMesh? ExtraMesh;

	public Dictionary<int, CharMaterialControlRuntimeData>? AllMaterialControlRuntimeDataMap;

	private int RuntimeDataIdGenerator;

	private readonly List<int> TempRemoveList = new List<int>();

	private string OwnerActorName = string.Empty;

	public bool EnableDebug;

	public PD_MaterialDebug_C? DebugInfo;

	private Stat? StatMaterialControllerTick;

	public void PrintCurrentInfo()
	{
		string text = string.Empty;
		foreach (CharMaterialControlRuntimeData value in AllMaterialControlRuntimeDataMap.Values)
		{
			text = text + "[" + ((UnrealUObject)value.DataCache.Data).GetName() + "]   ";
		}
		Log instance = Log.Instance;
		string empty = string.Empty;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("当前存在的角色特效DA", text);
		buffer[1] = ("Actor", OwnerActorName);
		instance.Info((ELogModule)75, (ELogAuthor)41, empty, (ReadOnlySpan<(string, object)>)buffer);
	}

	public override void Start()
	{
		base.Start();
		TempRemoveList.Clear();
		RuntimeDataIdGenerator = 0;
		EnableDebug = false;
		DebugInfo = new PD_MaterialDebug_C();
		AllMaterialControlRuntimeDataMap = new Dictionary<int, CharMaterialControlRuntimeData>();
		OwnerActorName = ((UnrealUObject)((UActorComponent)GetRenderingComponent()).GetOwner()).GetName();
		CharRenderBase component = RenderComponent.GetComponent(1);
		if (component == null)
		{
			Log.Instance.Error((ELogModule)75, (ELogAuthor)13, "材质控制器初始化失败，不存在CharMaterialContainer", new ReadOnlySpan<(string, object)>(("Actor", (object)OwnerActorName)));
			return;
		}
		MaterialContainer = (CharMaterialContainer)component;
		CharRenderBase component2 = RenderComponent.GetComponent(12);
		ExtraMesh = (CharExtraMesh)component2;
		string text = "Render_CharMaterialControllerTick_" + OwnerActorName;
		StatMaterialControllerTick = Stat.CreateNoFlameGraph(text, "", "");
		OnInitSuccess();
	}

	public bool GetRuntimeMaterialControllerValid(int id)
	{
		return AllMaterialControlRuntimeDataMap.ContainsKey(id);
	}

	public override void Update()
	{
		foreach (CharMaterialControlRuntimeData value2 in AllMaterialControlRuntimeDataMap.Values)
		{
			LogicalTimeDilationOut outVal = new LogicalTimeDilationOut
			{
				LogicalTimeDilation = 1f
			};
			float timeDilation = GetRenderingComponent().GetTimeDilation(outVal);
			double delta = Time.Instance.NowSeconds - value2.LastUpdateTime;
			value2.LastUpdateTime = Time.Instance.NowSeconds;
			value2.UpdateState(delta, timeDilation);
			value2.UpdateEffect(MaterialContainer);
			if (value2.IsDead)
			{
				TempRemoveList.Add(value2.Id);
			}
		}
		if (EnableDebug && DebugInfo != null)
		{
			DebugInfo.MaterialControllerList.Empty(0);
			foreach (KeyValuePair<int, CharMaterialControlRuntimeData> item in AllMaterialControlRuntimeDataMap)
			{
				DebugInfo.MaterialControllerList.Add(item.Key, item.Value.DataCache.DataName);
			}
		}
		if (TempRemoveList.Count <= 0)
		{
			return;
		}
		foreach (int tempRemove in TempRemoveList)
		{
			if (!AllMaterialControlRuntimeDataMap.TryGetValue(tempRemove, out CharMaterialControlRuntimeData value))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Actor", OwnerActorName);
				buffer[1] = ("handle", tempRemove);
				instance.Error((ELogModule)75, (ELogAuthor)26, "材质控制器句柄重复移除", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				value.Destroy();
				AllMaterialControlRuntimeDataMap.Remove(tempRemove);
				EventSystem.Instance.EmitWithTarget(RenderComponent, EEventName.OnRemoveMaterialController, tempRemove);
			}
		}
		TempRemoveList.Clear();
		UpdateRuntimeDataEffectState();
	}

	public void SetEffectProgress(float progress, int handleId)
	{
		if (AllMaterialControlRuntimeDataMap.TryGetValue(handleId, out CharMaterialControlRuntimeData value))
		{
			value.SetProgress(progress);
		}
	}

	public override void Destroy()
	{
		foreach (CharMaterialControlRuntimeData value in AllMaterialControlRuntimeDataMap.Values)
		{
			value.Destroy();
		}
		AllMaterialControlRuntimeDataMap = new Dictionary<int, CharMaterialControlRuntimeData>();
	}

	public void RemoveSkeletalMeshMaterialControllerData(string skelName)
	{
		foreach (CharMaterialControlRuntimeData value in AllMaterialControlRuntimeDataMap.Values)
		{
			if (value.SpecifiedMaterialIndexMap != null)
			{
				value.SpecifiedMaterialIndexMap.Remove(skelName);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("SkelName", skelName);
			buffer[1] = ("handleId", value.Id);
			instance.Info((ELogModule)75, (ELogAuthor)26, "移除材质控制器部件", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public override void OnResetRenderState()
	{
		if (AllMaterialControlRuntimeDataMap.Count > 0)
		{
			Log.Instance.Info((ELogModule)75, (ELogAuthor)41, "移除全部材质控制器", new ReadOnlySpan<(string, object)>(("Actor", (object)((UActorComponent)GetRenderingComponent()).GetOwner())));
		}
		foreach (CharMaterialControlRuntimeData value in AllMaterialControlRuntimeDataMap.Values)
		{
			value.IsDead = true;
			value.UpdateEffect(MaterialContainer);
			value.Destroy();
		}
		AllMaterialControlRuntimeDataMap.Clear();
	}

	public bool RemoveMaterialControllerData(int handle)
	{
		if (!AllMaterialControlRuntimeDataMap.TryGetValue(handle, out CharMaterialControlRuntimeData value))
		{
			return false;
		}
		((UnrealUObject)((UActorComponent)GetRenderingComponent()).GetOwner()).GetName();
		value.IsDead = true;
		value.UpdateEffect(MaterialContainer);
		value.Destroy();
		AllMaterialControlRuntimeDataMap.Remove(handle);
		UpdateRuntimeDataEffectState();
		return true;
	}

	public bool RemoveMaterialControllerDataWithEnding(int handle)
	{
		if (!AllMaterialControlRuntimeDataMap.TryGetValue(handle, out CharMaterialControlRuntimeData value))
		{
			return false;
		}
		((UnrealUObject)((UActorComponent)GetRenderingComponent()).GetOwner()).GetName();
		value.SetReadyToDie();
		return true;
	}

	public int AddMaterialControllerData(PD_CharacterControllerData_C? data, UObject? userData = null)
	{
		if (data == null)
		{
			Log.Instance.Error((ELogModule)75, (ELogAuthor)13, "添加的材质控制器数据为空", new ReadOnlySpan<(string, object)>(("Actor", (object)((UActorComponent)GetRenderingComponent()).GetOwner())));
			return -1;
		}
		if (AllMaterialControlRuntimeDataMap.Keys.Count > 20)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", ((UActorComponent)GetRenderingComponent()).GetOwner());
			buffer[1] = ("添加的材质控制器名称", data);
			instance.Error((ELogModule)75, (ELogAuthor)13, "材质控制器添加失败，超过单个角色的材质控制器队列数量，检查是否进行了材质控制器移除和材质控制器特效的持续时间", (ReadOnlySpan<(string, object)>)buffer);
		}
		RuntimeDataIdGenerator++;
		int runtimeDataIdGenerator = RuntimeDataIdGenerator;
		if (!DealWithExtraMesh(data, runtimeDataIdGenerator))
		{
			return -1;
		}
		CharMaterialControlRuntimeData charMaterialControlRuntimeData = new CharMaterialControlRuntimeData();
		charMaterialControlRuntimeData.Init(runtimeDataIdGenerator, data, userData);
		charMaterialControlRuntimeData.SetSpecifiedMaterialIndex(MaterialContainer);
		AllMaterialControlRuntimeDataMap.Add(runtimeDataIdGenerator, charMaterialControlRuntimeData);
		UpdateRuntimeDataEffectState();
		MaterialContainer.MarkForceUpdateThisFrame();
		return runtimeDataIdGenerator;
	}

	private void UpdateRuntimeDataEffectState()
	{
		List<CharMaterialControlRuntimeData> list = new List<CharMaterialControlRuntimeData>(AllMaterialControlRuntimeDataMap.Values);
		bool flag = false;
		list.Reverse();
		foreach (CharMaterialControlRuntimeData item in list)
		{
			if (flag)
			{
				item.RequestEffectStateRevert();
			}
			else
			{
				item.RequestEffectStateEnter();
			}
			if (item.DataCache.MaskOriginEffect)
			{
				flag = true;
			}
		}
	}

	public bool AddMaterialControllerDataDestroyCallback(int handle, Action<int> callback)
	{
		if (!AllMaterialControlRuntimeDataMap.TryGetValue(handle, out CharMaterialControlRuntimeData value))
		{
			return false;
		}
		((UActorComponent)GetRenderingComponent()).GetOwner();
		return value.AddDestroyCallback(callback);
	}

	public bool RemoveMaterialControllerDataDestroyCallback(int handle, Action<int> callback)
	{
		if (!AllMaterialControlRuntimeDataMap.TryGetValue(handle, out CharMaterialControlRuntimeData value))
		{
			return false;
		}
		((UnrealUObject)((UActorComponent)GetRenderingComponent()).GetOwner()).GetName();
		return value.RemoveDestroyCallback(callback);
	}

	protected bool DealWithExtraMesh(PD_CharacterControllerData_C data, int handle)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		if (data.SpecifiedBodyType != TEnumAsByte<ECharacterBodySpecifiedType>.op_Implicit(ECharacterBodySpecifiedType.ExtraBody))
		{
			return true;
		}
		if (ExtraMesh == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", ((UActorComponent)GetRenderingComponent()).GetOwner());
			buffer[1] = ("添加的材质控制器名称", data);
			instance.Error((ELogModule)75, (ELogAuthor)26, "材质控制器添加失败，ExtraMesh不存在", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (data.MaterialModifyType != TEnumAsByte<ECharacterControllerApplyType>.op_Implicit(ECharacterControllerApplyType.ReplaceMaterial))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Actor", ((UActorComponent)GetRenderingComponent()).GetOwner());
			buffer2[1] = ("添加的材质控制器名称", data);
			instance2.Error((ELogModule)75, (ELogAuthor)26, "材质控制器添加失败，ExtraMesh只支持材质替换", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (TEnumAsByte<ECharacterBodySpecifiedType>.op_Implicit(data.SpecifiedBodyType) == ECharacterBodySpecifiedType.ExtraBody)
		{
			string[] bodyNamesByBodyType = RenderConfig.GetBodyNamesByBodyType(ECharacterBodySpecifiedType.Body);
			string bodyName = bodyNamesByBodyType[0];
			ExtraMesh.EnsureExtraMesh(bodyName);
			ExtraMesh.AddExtraSkeletalMeshUsage(bodyName);
			AddMaterialControllerDataDestroyCallback(handle, (int _) =>
			{
				ExtraMesh?.RemoveExtraSkeletalMeshUsage(bodyName);
			});
			return true;
		}
		return false;
	}

	public override int GetComponentId()
	{
		return 2;
	}

	public override string GetStatName()
	{
		return "CharMaterialController";
	}
}
