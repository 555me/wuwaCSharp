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

public class UnderseaExperimentToggleItem : UiPanelBase
{
	public static class EComponents
	{
		public const int Cursor = 0;

		public const int PlayerIcon = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UnderseaExperimentToggleItem _003C_003E4__this;

		public EDeepSeaMapId deepSeaMapId;

		public UUIExtendToggle uiRoot;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UnderseaExperimentToggleItem underseaExperimentToggleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					underseaExperimentToggleItem.DeepSeaMapId = deepSeaMapId;
					UniTask val = underseaExperimentToggleItem.CreateThenShowByActorAsync(((UActorComponent)uiRoot).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__3>(ref val2, ref this);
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
				underseaExperimentToggleItem.RefreshPlayerIcon();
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

	private EDeepSeaMapId DeepSeaMapId = EDeepSeaMapId.Graveyard;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__3))]
	public UniTask Initialize(EDeepSeaMapId deepSeaMapId, UUIExtendToggle uiRoot)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitialize_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.deepSeaMapId = deepSeaMapId;
		obj.uiRoot = uiRoot;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitialize_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshPlayerIcon()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Nullable customizedThumbnailConfig = WorldMapConfig.Instance.GetCustomizedThumbnailConfig(DeepSeaMapId);
		int currentAreaId = AreaModel.Instance.GetCurrentAreaId(EAreaLevel.FirstLevel);
		int? num;
		if (!customizedThumbnailConfig.HasValue)
		{
			num = null;
		}
		else
		{
			CustomizedThumbnail valueOrDefault = customizedThumbnailConfig.GetValueOrDefault();
			num = valueOrDefault.AreaId;
		}
		bool uIActive = currentAreaId == num;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}
}
