using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolUpgradePopupView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponent
	{
		public const int BtnClose = 1;

		public const int UiVLayout = 2;

		public const int PnlItem = 3;

		public const int BtnCon = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolUpgradePopupView _003C_003E4__this;

		private SolarSchoolUpgradePopupParam _003Cparam_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolUpgradePopupView solarSchoolUpgradePopupView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0145;
				}
				object openParam = solarSchoolUpgradePopupView.OpenParam;
				_003Cparam_003E5__2 = openParam as SolarSchoolUpgradePopupParam;
				if (_003Cparam_003E5__2 != null && _003Cparam_003E5__2.AttrList.Count != 0)
				{
					UUIItem item = solarSchoolUpgradePopupView.GetItem(2);
					UUIItem item2 = solarSchoolUpgradePopupView.GetItem(3);
					if (item != null && item2 != null)
					{
						item2.SetUIActive(false);
						List<UniTask> list = new List<UniTask>();
						List<SolarSchoolAttrRankUpInfo>.Enumerator enumerator = _003Cparam_003E5__2.AttrList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								_ = enumerator.Current;
								UUIItem val2 = LguiUtil.Instance.CopyItem(item2, (USceneComponent?)(object)item);
								val2.SetUIActive(true);
								SolarSchoolUpgradeItem solarSchoolUpgradeItem = new SolarSchoolUpgradeItem();
								solarSchoolUpgradePopupView.Items.Add(solarSchoolUpgradeItem);
								list.Add(solarSchoolUpgradeItem.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner()));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_0145;
					}
				}
				goto end_IL_000e;
				IL_0145:
				val.GetResult();
				for (int i = 0; i < solarSchoolUpgradePopupView.Items.Count; i++)
				{
					solarSchoolUpgradePopupView.Items[i].Refresh(_003Cparam_003E5__2.AttrList[i], isSelected: false, i);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__2 = null;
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

	private readonly List<SolarSchoolUpgradeItem> Items = new List<SolarSchoolUpgradeItem>();

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(CloseSelf));
		num++;
		span2[num] = (4, new Action(CloseSelf));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		foreach (SolarSchoolUpgradeItem item in Items)
		{
			item.Destroy();
		}
		Items.Clear();
		(OpenParam as SolarSchoolUpgradePopupParam)?.CloseCallback?.Invoke();
	}
}
