using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

internal class RhythmShipChoseLevelItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipChoseLevelItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipChoseLevelItem rhythmShipChoseLevelItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					RhythmShipChoseStarItem rhythmShipChoseStarItem = new RhythmShipChoseStarItem();
					list.Add(rhythmShipChoseStarItem.CreateThenShowByActorAsync(((UActorComponent)rhythmShipChoseLevelItem.GetItem(4)).GetOwner()));
					RhythmShipChoseStarItem rhythmShipChoseStarItem2 = new RhythmShipChoseStarItem();
					list.Add(rhythmShipChoseStarItem2.CreateThenShowByActorAsync(((UActorComponent)rhythmShipChoseLevelItem.GetItem(5)).GetOwner()));
					RhythmShipChoseStarItem rhythmShipChoseStarItem3 = new RhythmShipChoseStarItem();
					list.Add(rhythmShipChoseStarItem3.CreateThenShowByActorAsync(((UActorComponent)rhythmShipChoseLevelItem.GetItem(6)).GetOwner()));
					rhythmShipChoseLevelItem.StarItemList.Add(rhythmShipChoseStarItem);
					rhythmShipChoseLevelItem.StarItemList.Add(rhythmShipChoseStarItem2);
					rhythmShipChoseLevelItem.StarItemList.Add(rhythmShipChoseStarItem3);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				rhythmShipChoseLevelItem.LevelSequencePlayerIns = new LevelSequencePlayer(rhythmShipChoseLevelItem.RootItem);
				rhythmShipChoseLevelItem.LevelSequencePlayerIns.BindSequenceCloseEvent(rhythmShipChoseLevelItem.OnLevelSequenceEnd);
				rhythmShipChoseLevelItem.GetExtendToggle(0).OnUndeterminedClicked.Add((Action)rhythmShipChoseLevelItem.OnToggleUndeterminedClicked);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private int LevelId;

	private bool IsLock;

	private bool HaveRedDotItem;

	private readonly List<RhythmShipChoseStarItem> StarItemList = new List<RhythmShipChoseStarItem>();

	public Action<int>? OnClickToggleCallBack;

	private LevelSequencePlayer? LevelSequencePlayerIns;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnRhythmShipRedDotRefresh, (Delegate)new Action<List<int>, List<int>, List<int>>(OnRhythmShipRedDotRefresh));
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnRhythmShipRedDotRefresh, (Delegate)new Action<List<int>, List<int>, List<int>>(OnRhythmShipRedDotRefresh));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnToggleUndeterminedClicked()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(LevelId);
		if (rhythmShipLevelById.HasValue)
		{
			RhythmShipModel instance = RhythmShipModel.Instance;
			RhythmShipLevel value = rhythmShipLevelById.Value;
			if (!instance.GetPlanetLevelUnlock(value.Planet))
			{
				ScrollingTipsController instance2 = ScrollingTipsController.Instance;
				RhythmShipModel instance3 = RhythmShipModel.Instance;
				value = rhythmShipLevelById.Value;
				instance2.ShowTipsByText(instance3.GetPlanetOpenLeftTimeString(value.Planet) ?? "");
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(RhythmShipModel.Instance.GetLevelLockTips(LevelId) ?? "RhythmShipLevelLockTips");
			}
		}
	}

	public void RefreshItem(int levelId, bool playTinyAni)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		LevelId = levelId;
		if (LevelId == 0)
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(LevelId);
		if (!rhythmShipLevelById.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		RhythmShipLevel value = rhythmShipLevelById.Value;
		instance.SetLocalTextNew(text, value.Name);
		value = rhythmShipLevelById.Value;
		SetTextureByPath(value.IconTexture, GetTexture(1));
		Dictionary<int, RhythmSubLevelPb> subLevelInfoMapByLevelId = RhythmShipModel.Instance.GetSubLevelInfoMapByLevelId(LevelId);
		RhythmShipModel.Instance.LevelSubLevelInfoMap.TryGetValue(LevelId, out List<int> value2);
		value2 = value2 ?? new List<int>();
		for (int i = 0; i < StarItemList.Count; i++)
		{
			RhythmShipChoseStarItem rhythmShipChoseStarItem = StarItemList[i];
			bool flag = i < value2.Count;
			rhythmShipChoseStarItem.SetUiActive(flag);
			if (flag)
			{
				RhythmSubLevelPb value3 = null;
				subLevelInfoMapByLevelId?.TryGetValue(value2[i], out value3);
				bool lightItemActive = value3 != null && value3.Cleared;
				rhythmShipChoseStarItem.SetLightItemActive(lightItemActive);
			}
		}
		IsLock = !RhythmShipModel.Instance.GetLevelIsUnlock(LevelId);
		GetExtendToggle(0).SetToggleState((EToggleState)(IsLock ? 2 : 0), false, false, false);
		GetItem(9).SetUIActive(IsLock);
		RefreshRedDotItem();
		UiResourceConfig instance2 = UiResourceConfig.Instance;
		value = rhythmShipLevelById.Value;
		string resourcePath = instance2.GetResourcePath("T_RhythmShipLevelNum0" + value.SortNumber);
		SetTextureByPath(resourcePath, GetTexture(2));
		RhythmShipConfig instance3 = RhythmShipConfig.Instance;
		value = rhythmShipLevelById.Value;
		Nullable rhythmShipPlanetById = instance3.GetRhythmShipPlanetById(value.Planet);
		int num;
		if (!rhythmShipPlanetById.HasValue)
		{
			num = 1;
		}
		else
		{
			RhythmShipPlanet value4 = rhythmShipPlanetById.Value;
			num = value4.LevelType;
		}
		ERhythmShipLevelBgType eRhythmShipLevelBgType = (ERhythmShipLevelBgType)num;
		GetItem(7).SetUIActive(eRhythmShipLevelBgType == ERhythmShipLevelBgType.BgA);
		GetItem(8).SetUIActive(eRhythmShipLevelBgType == ERhythmShipLevelBgType.BgB);
		if (playTinyAni)
		{
			LevelSequencePlayerIns?.PlayLevelSequenceByName("Tiny");
		}
	}

	private void RefreshRedDotItem()
	{
		HaveRedDotItem = RhythmShipModel.Instance.GetLevelRedDotActive(LevelId);
		GetItem(11).SetUIActive(HaveRedDotItem);
	}

	private void OnClickToggle(EToggleState state)
	{
		OnClickToggleCallBack?.Invoke(LevelId);
	}

	private void OnRhythmShipRedDotRefresh(List<int>? planet, List<int>? subLevel, List<int>? role)
	{
		if (subLevel == null || !HaveRedDotItem)
		{
			return;
		}
		RhythmShipModel.Instance.LevelSubLevelInfoMap.TryGetValue(LevelId, out List<int> value);
		foreach (int item in subLevel)
		{
			if (value != null && value.Contains(item))
			{
				RefreshRedDotItem();
				break;
			}
		}
	}

	public void SetToggleSelect(bool isSelect)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelect ? 1 : (IsLock ? 2 : 0)), false, false, false);
	}

	public void LevelSequencePlayerPlay(string name)
	{
		LevelSequencePlayerIns?.PlayOrReplaySequenceByName(name);
	}

	private void OnLevelSequenceEnd(string name)
	{
		if (name == "Big" || name == "Small")
		{
			if (!IsLock && !RhythmShipModel.Instance.GetLocalHavePlayAniByLevelId(LevelId))
			{
				GetItem(9).SetUIActive(true);
				LevelSequencePlayerIns?.PlayLevelSequenceByName("Unlock");
				RhythmShipModel.Instance.SetLocalHavePlayAniLevelId(LevelId);
			}
		}
		else
		{
			GetItem(9).SetUIActive(IsLock);
		}
	}
}
