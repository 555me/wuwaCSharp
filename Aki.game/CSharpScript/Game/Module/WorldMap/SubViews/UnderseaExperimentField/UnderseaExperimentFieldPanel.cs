using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.UnderseaExperimentField;

public class UnderseaExperimentFieldPanel : UiPanelBase
{
	public static class EComponents
	{
		public const int TogGraveyard = 0;

		public const int TogCultivationField = 1;

		public const int TogEnergyField = 2;

		public const int TogSanctuary = 3;

		public const int TogMainTower = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UnderseaExperimentFieldPanel _003C_003E4__this;

		public UUIItem uiRoot;

		public Action<int> checkedCallback;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UnderseaExperimentFieldPanel underseaExperimentFieldPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0213;
					}
					val2 = underseaExperimentFieldPanel.CreateThenShowByResourceIdAsync("UiItem_MiniMapLayout", uiRoot);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				underseaExperimentFieldPanel.CheckedCallback = checkedCallback;
				int num2 = AreaModel.Instance?.GetCurrentAreaId(EAreaLevel.SecondLevel) ?? 0;
				List<UniTask> list = new List<UniTask>();
				Dictionary<EDeepSeaMapId, int>.Enumerator enumerator = underseaExperimentFieldPanel.SeaMapIdToComponent.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						var (eDeepSeaMapId2, name) = enumerator.Current;
						UUIExtendToggle extendToggle = underseaExperimentFieldPanel.GetExtendToggle(name);
						list.Add(underseaExperimentFieldPanel.InitializeToggleItem(eDeepSeaMapId2, extendToggle));
						Nullable val3 = WorldMapConfig.Instance?.GetCustomizedThumbnailConfig(eDeepSeaMapId2);
						CustomizedThumbnail valueOrDefault;
						if (val3.HasValue)
						{
							valueOrDefault = val3.GetValueOrDefault();
							if (valueOrDefault.DefaultSelected && underseaExperimentFieldPanel.CurrentMapId == EDeepSeaMapId.None)
							{
								underseaExperimentFieldPanel.CurrentMapId = eDeepSeaMapId2;
							}
						}
						int? num4;
						if (!val3.HasValue)
						{
							num4 = null;
						}
						else
						{
							valueOrDefault = val3.GetValueOrDefault();
							num4 = valueOrDefault.AreaId;
						}
						if (num2 == num4)
						{
							underseaExperimentFieldPanel.CurrentMapId = eDeepSeaMapId2;
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (underseaExperimentFieldPanel.CurrentMapId == EDeepSeaMapId.None)
				{
					underseaExperimentFieldPanel.CurrentMapId = EDeepSeaMapId.Graveyard;
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0213;
				IL_0213:
				val.GetResult();
				underseaExperimentFieldPanel.RefreshToggleState();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeToggleItem_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EDeepSeaMapId mapId;

		public UUIExtendToggle uiRoot;

		public UnderseaExperimentFieldPanel _003C_003E4__this;

		private UnderseaExperimentToggleItem _003CtoggleItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UnderseaExperimentFieldPanel underseaExperimentFieldPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CtoggleItem_003E5__2 = new UnderseaExperimentToggleItem();
					UniTask val = _003CtoggleItem_003E5__2.Initialize(mapId, uiRoot);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeToggleItem_003Ed__7>(ref val2, ref this);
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
				underseaExperimentFieldPanel.Toggles[mapId] = _003CtoggleItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtoggleItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtoggleItem_003E5__2 = null;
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

	private EDeepSeaMapId CurrentMapId;

	private readonly Dictionary<EDeepSeaMapId, int> SeaMapIdToComponent = new Dictionary<EDeepSeaMapId, int>
	{
		[EDeepSeaMapId.Graveyard] = 0,
		[EDeepSeaMapId.CultivationField] = 1,
		[EDeepSeaMapId.EnergyField] = 2,
		[EDeepSeaMapId.Sanctuary] = 3,
		[EDeepSeaMapId.MainTower] = 4
	};

	private readonly Dictionary<EDeepSeaMapId, UnderseaExperimentToggleItem> Toggles = new Dictionary<EDeepSeaMapId, UnderseaExperimentToggleItem>();

	private Action<int>? CheckedCallback;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action<EToggleState>)((EToggleState toggleState) =>
		{
			RefreshToggleItem(EDeepSeaMapId.Graveyard);
		}));
		num++;
		span2[num] = (1, (Action<EToggleState>)((EToggleState toggleState) =>
		{
			RefreshToggleItem(EDeepSeaMapId.CultivationField);
		}));
		num++;
		span2[num] = (2, (Action<EToggleState>)((EToggleState toggleState) =>
		{
			RefreshToggleItem(EDeepSeaMapId.EnergyField);
		}));
		num++;
		span2[num] = (3, (Action<EToggleState>)((EToggleState toggleState) =>
		{
			RefreshToggleItem(EDeepSeaMapId.Sanctuary);
		}));
		num++;
		span2[num] = (4, (Action<EToggleState>)((EToggleState toggleState) =>
		{
			RefreshToggleItem(EDeepSeaMapId.MainTower);
		}));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__6))]
	public UniTask Initialize(UUIItem uiRoot, Action<int> checkedCallback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitialize_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiRoot = uiRoot;
		obj.checkedCallback = checkedCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitialize_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitializeToggleItem_003Ed__7))]
	private UniTask InitializeToggleItem(EDeepSeaMapId mapId, UUIExtendToggle uiRoot)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeToggleItem_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mapId = mapId;
		obj.uiRoot = uiRoot;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeToggleItem_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshToggleItem(EDeepSeaMapId deepSeaMapId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		CurrentMapId = deepSeaMapId;
		Nullable val = WorldMapConfig.Instance?.GetCustomizedThumbnailConfig(deepSeaMapId);
		Action<int>? checkedCallback = CheckedCallback;
		if (checkedCallback != null)
		{
			int obj;
			if (!val.HasValue)
			{
				obj = 0;
			}
			else
			{
				CustomizedThumbnail valueOrDefault = val.GetValueOrDefault();
				obj = valueOrDefault.MarkId;
			}
			checkedCallback(obj);
		}
		RefreshToggleState();
	}

	private void RefreshToggleState()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (eDeepSeaMapId2, name) in SeaMapIdToComponent)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(name);
			EToggleState val = (EToggleState)((CurrentMapId == eDeepSeaMapId2) ? 1 : 0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState(val, false, false, false);
			}
		}
	}
}
