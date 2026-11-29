using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeAreaStrongholdContainer : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateStrongholdItemAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeAreaStrongholdContainer _003C_003E4__this;

		public FlagChallengeStrongholdData data;

		private FlagChallengeAreaStrongholdItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeAreaStrongholdContainer flagChallengeAreaStrongholdContainer = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = flagChallengeAreaStrongholdContainer.GetItem(1);
					string resourceId = (data.IsBossStronghold() ? "UiItem_UnoccupiedFlagBoss" : "UiItem_UnoccupiedFlagLarger");
					_003Citem_003E5__2 = new FlagChallengeAreaStrongholdItem(data);
					UniTask val = _003Citem_003E5__2.CreateByResourceIdAsync(resourceId, item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateStrongholdItemAsync_003Ed__10>(ref val2, ref this);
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
				_003Citem_003E5__2.GetRootItem().SetUIRelativeLocation(data.GetUiRelativePos());
				_003Citem_003E5__2.SetClickCallback(flagChallengeAreaStrongholdContainer.OnItemToggleCallback);
				_003Citem_003E5__2.SetUiActive(visibility: true);
				flagChallengeAreaStrongholdContainer.StrongholdItemMap[data.Id] = _003Citem_003E5__2;
				if (!data.IsBossStronghold() && Info.Instance.IsPcPlatform())
				{
					_003Citem_003E5__2.GetRootItem().SetUIItemScale(new FVector(0.8f, 0.8f, 1f));
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeAreaStrongholdContainer _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeAreaStrongholdContainer flagChallengeAreaStrongholdContainer = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<FlagChallengeStrongholdData>.Enumerator enumerator = FlagChallengeModel.Instance.GetFlagChallengeData(flagChallengeAreaStrongholdContainer.ActivityId).GetAreaStrongholdDataList(flagChallengeAreaStrongholdContainer.AreaId).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							FlagChallengeStrongholdData current = enumerator.Current;
							list.Add(flagChallengeAreaStrongholdContainer.CreateStrongholdItemAsync(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private readonly int ActivityId;

	private readonly int LevelId;

	private readonly int AreaId;

	private readonly Dictionary<int, FlagChallengeAreaStrongholdItem> StrongholdItemMap = new Dictionary<int, FlagChallengeAreaStrongholdItem>();

	private Action<int>? ItemSelectChangeCallback;

	private int? SelectedStrongholdId;

	public FlagChallengeAreaStrongholdContainer(int activityId, int levelId, int areaId)
	{
		ActivityId = activityId;
		LevelId = levelId;
		AreaId = areaId;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		FlagChallengeLevel value = FlagChallengeConfig.Instance.GetLevelConfig(LevelId).Value;
		int uiStyle = value.UiStyle;
		FlagChallengeArea value2 = FlagChallengeConfig.Instance.GetAreaConfig(AreaId).Value;
		int uiPos = value2.UiPos;
		string dynamicRes = FlagChallengeUtils.GetDynamicRes((EFlagChallengeUiStyleType)uiStyle, "AreaDetailItemBg", uiPos);
		UUITexture bgTex = GetTexture(0);
		SetTextureByPath(UiResourceConfig.Instance.GetResourcePath(dynamicRes), bgTex, null, (bool _) =>
		{
			((UUITextureBase)bgTex).SetSizeFromTexture();
		});
	}

	[AsyncStateMachine(typeof(_003CCreateStrongholdItemAsync_003Ed__10))]
	private UniTask CreateStrongholdItemAsync(FlagChallengeStrongholdData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateStrongholdItemAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateStrongholdItemAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetItemSelectChangeCallback(Action<int> callback)
	{
		ItemSelectChangeCallback = callback;
	}

	public void SetItemSelect(int id)
	{
		if (StrongholdItemMap.TryGetValue(id, out FlagChallengeAreaStrongholdItem value))
		{
			value?.SetSelected(isSelected: true, bFireEvent: true);
		}
	}

	private void OnItemToggleCallback(int id)
	{
		if (SelectedStrongholdId.HasValue && SelectedStrongholdId != id && StrongholdItemMap.TryGetValue(SelectedStrongholdId.Value, out FlagChallengeAreaStrongholdItem value))
		{
			value.SetSelected(isSelected: false);
		}
		SelectedStrongholdId = id;
		ItemSelectChangeCallback?.Invoke(id);
	}

	public FlagChallengeAreaStrongholdItem? GetBossStrongholdItem()
	{
		foreach (FlagChallengeAreaStrongholdItem value in StrongholdItemMap.Values)
		{
			if (value.GetIsBoss())
			{
				return value;
			}
		}
		return null;
	}
}
