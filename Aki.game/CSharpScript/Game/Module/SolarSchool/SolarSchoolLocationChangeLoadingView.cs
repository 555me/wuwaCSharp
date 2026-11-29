using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolLocationChangeLoadingView : UiTickViewBase
{
	private static class EComponents
	{
		public const int LocationIcon = 0;

		public const int LocationName = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolLocationChangeLoadingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected Obj, but got Unknown
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolLocationChangeLoadingView solarSchoolLocationChangeLoadingView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					solarSchoolLocationChangeLoadingView.Param = (SolarSchoolLocationChangeLoadingParam)solarSchoolLocationChangeLoadingView.OpenParam;
					string text = ConfigAvgLocationChangeLang.GetLocalText(solarSchoolLocationChangeLoadingView.Param.Config.Text, (string)null) ?? string.Empty;
					solarSchoolLocationChangeLoadingView.GetText(1).SetText(text, true);
					UUITexture texture = solarSchoolLocationChangeLoadingView.GetTexture(0);
					bool flag = !string.IsNullOrEmpty(solarSchoolLocationChangeLoadingView.Param.Config.IconPath);
					((UUIItem)texture).SetUIActive(flag);
					if (!flag)
					{
						goto IL_012d;
					}
					UniTaskCompletionSource completion = new UniTaskCompletionSource();
					solarSchoolLocationChangeLoadingView.SetTextureByPath(solarSchoolLocationChangeLoadingView.Param.Config.IconPath, texture, null, (bool _) =>
					{
						completion.TrySetResult();
					});
					UniTask task = completion.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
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
				goto IL_012d;
				IL_012d:
				TArray<UUIItem> attachUIChildren = solarSchoolLocationChangeLoadingView.GetRootItem().GetAttachUIChildren();
				try
				{
					Enumerator<UUIItem> enumerator = attachUIChildren.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							UUIItem current = enumerator.Current;
							if (current.GetDisplayName() == "UiItem_LayerBg_Prefab")
							{
								solarSchoolLocationChangeLoadingView.CoverItem = current;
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
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)attachUIChildren)?.Dispose();
					}
				}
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

	private SolarSchoolLocationChangeLoadingParam Param;

	private UUIItem CoverItem;

	private bool Covered;

	public SolarSchoolLocationChangeLoadingView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		Param.Transition.OnLoadingViewReady(this);
	}

	protected override void OnTick(float delta)
	{
		Param.Transition.UpdateLoadingSequence();
		if (!Covered && Param.Transition.IsLoadingSequencePlaying && CoverItem.GetAlpha() >= 1f)
		{
			ApplyLocation();
		}
	}

	protected override void OnAfterShow()
	{
		ApplyLocation();
	}

	private void ApplyLocation()
	{
		if (!Covered)
		{
			Covered = true;
			Param.CoveredCallback();
		}
	}
}
