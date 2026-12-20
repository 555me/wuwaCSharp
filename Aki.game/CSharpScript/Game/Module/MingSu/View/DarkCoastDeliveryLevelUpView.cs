using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MingSu.View;

public class DarkCoastDeliveryLevelUpView : UiViewBase
{
	private static class EComponent
	{
		public const int CloseBtn = 0;

		public const int PreLevelTexture = 1;

		public const int CurLevelTexture = 2;

		public const int VisionLayout = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DarkCoastDeliveryLevelUpView _003C_003E4__this;

		private DarkCoastDeliveryLevelUpViewData _003CviewData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DarkCoastDeliveryLevelUpView darkCoastDeliveryLevelUpView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e8;
				}
				_003CviewData_003E5__2 = darkCoastDeliveryLevelUpView.OpenParam as DarkCoastDeliveryLevelUpViewData;
				if (_003CviewData_003E5__2 != null)
				{
					darkCoastDeliveryLevelUpView.VisionLayout = new GenericLayout<DarkCoastDeliveryLevelUpItem, DarkCoastDeliveryLevelData>((UUILayoutBase)(object)darkCoastDeliveryLevelUpView.GetHorizontalLayout(3), darkCoastDeliveryLevelUpView.InitLevelUpItem);
					List<DarkCoastDeliveryLevelData> levelDataList = _003CviewData_003E5__2.GetLevelDataList();
					UniTask val2 = darkCoastDeliveryLevelUpView.VisionLayout.RefreshByDataAsync(levelDataList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_00e8;
				}
				Log.Instance.Error((ELogModule)60, (ELogAuthor)59, "DarkCoastDeliveryLevelUpView 无效输入", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00e8:
				val.GetResult();
				string levelTexture = _003CviewData_003E5__2.GetLevelTexture(_003CviewData_003E5__2.PreLevel);
				string levelTexture2 = _003CviewData_003E5__2.GetLevelTexture(_003CviewData_003E5__2.CurLevel);
				darkCoastDeliveryLevelUpView.SetTextureShowUntilLoaded(levelTexture, darkCoastDeliveryLevelUpView.GetTexture(1));
				darkCoastDeliveryLevelUpView.SetTextureShowUntilLoaded(levelTexture2, darkCoastDeliveryLevelUpView.GetTexture(2));
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CviewData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CviewData_003E5__2 = null;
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

	private GenericLayout<DarkCoastDeliveryLevelUpItem, DarkCoastDeliveryLevelData>? VisionLayout;

	public DarkCoastDeliveryLevelUpView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIHorizontalLayout))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickCloseBtn)) };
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

	private DarkCoastDeliveryLevelUpItem InitLevelUpItem()
	{
		return new DarkCoastDeliveryLevelUpItem();
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}
}
