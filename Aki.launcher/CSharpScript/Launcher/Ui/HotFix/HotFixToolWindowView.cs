using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.Ui.HotFix.NetWorkDetection;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixToolWindowView : LaunchComponentsAction
{
	private static class EComponents
	{
		public const int BtnMask = 0;

		public const int BtnBack = 1;

		public const int TxtTile = 2;

		public const int BtnClean = 3;

		public const int BtnLog = 4;

		public const int BtnNet = 5;

		public const int RepairPop = 101;

		public const int NetworkDetectPop = 102;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixToolWindowView _003C_003E4__this;

		public UObject worldContext;

		private Awaiter<HotFixPopupRepairView> _003C_003Eu__1;

		private Awaiter<HotFixNetworkDetectionView> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotFixToolWindowView hotFixToolWindowView = _003C_003E4__this;
			try
			{
				Awaiter<HotFixPopupRepairView> val3;
				Awaiter<HotFixNetworkDetectionView> val2;
				Awaiter val;
				UniTask val4;
				switch (num)
				{
				default:
					val3 = hotFixToolWindowView.AttachElementAsyncFromPath<HotFixPopupRepairView>(101, "/Game/Aki/UI/Module/HotFix/Prefab/UiView_HotFixPopup.UiView_HotFixPopup").GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotFixPopupRepairView>, _003CLoadAsync_003Ed__1>(ref val3, ref this);
						return;
					}
					goto IL_007e;
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007e;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ef;
				case 2:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00ef:
					val4 = val2.GetResult().LoadAsync(worldContext);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadAsync_003Ed__1>(ref val, ref this);
						return;
					}
					break;
					IL_007e:
					val3.GetResult();
					hotFixToolWindowView.SetRepairItemActive(value: false);
					val2 = hotFixToolWindowView.AttachElementAsyncFromPath<HotFixNetworkDetectionView>(102, "/Game/Aki/UI/Module/HotFix/Prefab/UiView_NetDetection.UiView_NetDetection").GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotFixNetworkDetectionView>, _003CLoadAsync_003Ed__1>(ref val2, ref this);
						return;
					}
					goto IL_00ef;
				}
				val.GetResult();
				hotFixToolWindowView.SetNetworkDetectItemActive(value: false);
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

	[AsyncStateMachine(typeof(_003CLoadAsync_003Ed__1))]
	public UniTask LoadAsync(UObject worldContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.worldContext = worldContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetRepairItemActive(bool value)
	{
		GetElement<HotFixPopupRepairView>(101).SetActive(value);
	}

	private void SetNetworkDetectItemActive(bool value)
	{
		GetElement<HotFixNetworkDetectionView>(102).SetActive(value);
	}

	protected override void OnStart()
	{
		AttachElement<HotFixButtonItem>(3).BindClickCallback(OnCleanBtnClick);
		HotFixButtonItem? hotFixButtonItem = AttachElement<HotFixButtonItem>(4);
		hotFixButtonItem.BindClickCallback(OnLogBtnClick);
		hotFixButtonItem.SetActive(visibility: false);
		AttachElement<HotFixButtonItem>(5).BindClickCallback(OnNetBtnClick);
		GetButton(1).OnClickCallBack.Bind((Action)OnBackBtnClick);
	}

	private void OnCleanBtnClick()
	{
		SetRepairItemActive(value: true);
	}

	private void OnLogBtnClick()
	{
	}

	private void OnNetBtnClick()
	{
		SetNetworkDetectItemActive(value: true);
	}

	private void OnBackBtnClick()
	{
		SetActive(visibility: false);
	}
}
