using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.PreDownload;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PreDownloadView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IPreDownloadUiEvent
{
	private enum EChildComponentType
	{
		CloseBtn,
		FuncBtn,
		ProgressBar,
		TextNumber,
		TextPatch,
		PreviewTex,
		TextProgress,
		FuncBtnTxt
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBinPatchProgress_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PreDownloadView _003C_003E4__this;

		public bool bNeedWait;

		public float rate;

		public string textId;

		public string[] args;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PreDownloadView preDownloadView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UUIButtonComponent? button = preDownloadView.GetButton(1);
					if (button != null)
					{
						((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
					}
					PreDownloadModel.Instance?.OnBinPatch(bNeedWait, rate, textId, args);
					preDownloadView.RateCount = rate;
					string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("PreDownload_BinPatch");
					UUIText? text = preDownloadView.GetText(6);
					if (text != null)
					{
						text.SetText(multiTextByKey, true);
					}
					UUITexture? texture = preDownloadView.GetTexture(2);
					if (texture != null)
					{
						texture.SetFillAmount(rate);
					}
					UUIText? text2 = preDownloadView.GetText(4);
					if (text2 != null)
					{
						text2.SetText("", true);
					}
					string text3 = (rate * 100f).ToString("F2") + "%";
					UUIText? text4 = preDownloadView.GetText(3);
					if (text4 != null)
					{
						text4.SetText(text3, true);
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBinPatchProgress_003Ed__16>(ref val, ref this);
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
	private struct _003CShowDialog_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string contentId;

		public string[] contentArgs;

		public string rightId;

		public string titleId;

		public string middleId;

		public string leftId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0261;
				}
				LauncherLog.Instance.Info("PreDownload Get ShowDialog with ", new ReadOnlySpan<(string, object)>(("contentId", (object)contentId)));
				LauncherLog.Instance.Info("PreDownload Get ShowDialog with Args", new ReadOnlySpan<(string, object)>(("contentId", (object)contentArgs)));
				if (!(rightId == "HotFixUseNetworkDownload"))
				{
					string localText = PreDownloadController.Instance.GetLocalText(titleId);
					string localText2 = PreDownloadController.Instance.GetLocalText(contentId, contentArgs);
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					bool isSpaceEmpty = contentId == "HotFixNotEnoughSpace";
					PreDownloadModel.Instance.PausePreDownload(isSpaceEmpty ? EPreDownloadPauseType.NoSpace : EPreDownloadPauseType.NetSwitch);
					if (!string.IsNullOrEmpty(middleId))
					{
						ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PreDownloadErrorOneBtn);
						confirmBoxDataNew.SetTitle(localText);
						confirmBoxDataNew.SetTextArgs(localText2);
						confirmBoxDataNew.SetBtnText(0, PreDownloadController.Instance.GetLocalText(middleId));
						confirmBoxDataNew.FunctionMap.Add(1, () =>
						{
							customPromise.SetResult(true);
						});
						ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
					}
					else
					{
						ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.PreDownloadErrorTwoBtn);
						confirmBoxDataNew2.SetTitle(localText);
						confirmBoxDataNew2.SetTextArgs(localText2);
						confirmBoxDataNew2.SetBtnText(0, PreDownloadController.Instance.GetLocalText(leftId));
						confirmBoxDataNew2.SetBtnText(1, PreDownloadController.Instance.GetLocalText(rightId));
						confirmBoxDataNew2.FunctionMap.Add(1, () =>
						{
							customPromise.SetResult(false);
							EventSystem.Instance.Emit(EEventName.PreDownloadStateUpdate);
						});
						confirmBoxDataNew2.FunctionMap.Add(2, () =>
						{
							customPromise.SetResult(!isSpaceEmpty);
							EventSystem.Instance.Emit(EEventName.PreDownloadStateUpdate);
						});
						ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
					}
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowDialog_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0261;
				}
				result = PreDownloadManager.Get().IsDownloading();
				goto end_IL_0007;
				IL_0261:
				result = val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CUpdatePatchDownProgress_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PreDownloadView _003C_003E4__this;

		public bool bNeedWait;

		public float rate;

		public string fileName;

		public string speedText;

		public string sizeCurrent;

		public string sizeTotal;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PreDownloadView preDownloadView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UUIButtonComponent? button = preDownloadView.GetButton(1);
					if (button != null)
					{
						((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
					}
					bool flag = PreDownloadManager.Get().IsDownloading();
					PreDownloadModel.Instance?.OnUpdateDownData(bNeedWait, rate, fileName, flag ? speedText : "0B/s", sizeCurrent, sizeTotal);
					preDownloadView.RateCount = rate;
					preDownloadView.FileName = fileName;
					preDownloadView.SizeCurrent = sizeCurrent;
					preDownloadView.SizeTotal = sizeTotal;
					string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(flag ? "PreDownload_Downloading" : "PreDownload_IsPausing");
					UUIText? text = preDownloadView.GetText(6);
					if (text != null)
					{
						text.SetText(multiTextByKey, true);
					}
					UUITexture? texture = preDownloadView.GetTexture(2);
					if (texture != null)
					{
						texture.SetFillAmount(rate);
					}
					UUIText? text2 = preDownloadView.GetText(4);
					if (text2 != null)
					{
						text2.SetText(fileName, true);
					}
					string text3 = $"{(flag ? speedText : "0B/s")}({sizeCurrent}/{sizeTotal})  {(rate * 100f).ToString("F2")}%";
					UUIText? text4 = preDownloadView.GetText(3);
					if (text4 != null)
					{
						text4.SetText(text3, true);
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdatePatchDownProgress_003Ed__15>(ref val, ref this);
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

	private const int BTN_INTERVAL = 1000;

	private double LastClickTime;

	private float RateCount;

	private string FileName = "";

	private string SizeCurrent = "";

	private string SizeTotal = "";

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickClose));
		num++;
		span2[num] = (1, new Action(OnClickFunc));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_PreDownloadBg");
		SetTextureByPath(resourcePath, GetTexture(5));
		PreDownloadManager.Get().SetView((IPreDownloadUiEvent)(object)this);
	}

	protected override void OnBeforeShow()
	{
		LastClickTime = 0.0;
		InitDownloadShow();
	}

	protected override void OnAfterShow()
	{
		if (!PreDownloadManager.Get().IsDownloading())
		{
			if (UKuroLauncherLibrary.GetNetworkConnectionType() == 3)
			{
				PreDownloadController.Instance.OnCellNetTypeChanged();
			}
			else if (!PreDownloadModel.Instance.GetHasStartDownload())
			{
				PreDownloadModel.Instance.StartPreDownload();
				OnStateUpdate(false);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		PreDownloadModel.Instance.ClearView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PreDownloadStateUpdate, (Action)OnStateUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PreDownloadStateUpdate, (Action)OnStateUpdate);
	}

	[AsyncStateMachine(typeof(_003CUpdatePatchDownProgress_003Ed__15))]
	public UniTask UpdatePatchDownProgress(bool bNeedWait, float rate, string fileName, string speedText, string sizeCurrent, string sizeTotal)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdatePatchDownProgress_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bNeedWait = bNeedWait;
		obj.rate = rate;
		obj.fileName = fileName;
		obj.speedText = speedText;
		obj.sizeCurrent = sizeCurrent;
		obj.sizeTotal = sizeTotal;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdatePatchDownProgress_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CBinPatchProgress_003Ed__16))]
	public UniTask BinPatchProgress(bool bNeedWait, float rate, string textId, params string[] args)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CBinPatchProgress_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bNeedWait = bNeedWait;
		obj.rate = rate;
		obj.textId = textId;
		obj.args = args;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBinPatchProgress_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowDialog_003Ed__17))]
	public UniTask<bool> ShowDialog(bool bSelect, string titleId, string contentId, string leftId, string rightId, string middleId, params string[] contentArgs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		_003CShowDialog_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.titleId = titleId;
		obj.contentId = contentId;
		obj.leftId = leftId;
		obj.rightId = rightId;
		obj.middleId = middleId;
		obj.contentArgs = contentArgs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowDialog_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickClose()
	{
		if (!PreDownloadManager.Get().IsDownloading())
		{
			PreDownloadController.Instance.ClosePreDownloadView();
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PreDownloadOnClickedClose);
		confirmBoxDataNew.FunctionMap.Add(2, ConfirmFunc);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		static void ConfirmFunc()
		{
			PreDownloadController.Instance.ClosePreDownloadView();
		}
	}

	private void OnClickFunc()
	{
		if (!PreDownloadManager.Get().IsComplete())
		{
			int num = 1000;
			if (LastClickTime == 0.0 || Time.Instance.Now - LastClickTime >= (double)num)
			{
				LastClickTime = Time.Instance.Now;
				PreDownloadModel.Instance.SwitchResumeOrPause();
			}
		}
	}

	private void OnStateUpdate()
	{
		OnStateUpdate(false);
	}

	private void OnStateUpdate(bool isInit = false)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		IPreDownload val = PreDownloadManager.Get();
		bool flag = val.IsComplete();
		UUIText text = GetText(7);
		bool flag2 = val.IsDownloading();
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("is complete", flag);
		buffer[1] = ("is downloading", flag2);
		instance.Info("get pre download state update", (ReadOnlySpan<(string, object)>)buffer);
		if (flag)
		{
			UUIButtonComponent? button = GetButton(1);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			}
			string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("PreDownload_Complete");
			if (text != null)
			{
				text.SetText(multiTextByKey, true);
			}
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(UpdatePatchDownProgress(bNeedWait: false, RateCount, "", "0B/s", SizeTotal, SizeTotal), (Action)(() =>
			{
				string multiTextByKey3 = TextConfig.Instance.GetMultiTextByKey("PreDownload_Complete");
				UUIText? text2 = GetText(6);
				if (text2 != null)
				{
					text2.SetText(multiTextByKey3, true);
				}
			})));
		}
		else
		{
			string multiTextByKey2 = TextConfig.Instance.GetMultiTextByKey(flag2 ? "PreDownload_Pause" : "PreDownload_Play");
			if (text != null)
			{
				text.SetText(multiTextByKey2, true);
			}
			if (!isInit && !flag2 && !PreDownloadModel.Instance.IsBinPatching())
			{
				UniTaskExtensions.Forget(UpdatePatchDownProgress(bNeedWait: false, RateCount, FileName, "0B/s", SizeCurrent, SizeTotal));
			}
		}
	}

	private void InitDownloadShow()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		OnStateUpdate(isInit: true);
		bool flag = PreDownloadModel.Instance.IsBinPatching();
		UUIText text = GetText(6);
		UUITexture texture = GetTexture(2);
		UUIText text2 = GetText(4);
		UUIText text3 = GetText(3);
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!flag);
		}
		if (flag && PreDownloadModel.Instance.BinPatch != null)
		{
			BinPatchData binPatch = PreDownloadModel.Instance.BinPatch;
			string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("PreDownload_BinPatch");
			if (text != null)
			{
				text.SetText(multiTextByKey, true);
			}
			if (texture != null)
			{
				texture.SetFillAmount(binPatch.Rate);
			}
			if (text2 != null)
			{
				text2.SetText("", true);
			}
			string text4 = (binPatch.Rate * 100f).ToString("F2") + "%";
			if (text3 != null)
			{
				text3.SetText(text4, true);
			}
		}
		else if (PreDownloadModel.Instance.UpdateData != null)
		{
			UpdateDownData updateData = PreDownloadModel.Instance.UpdateData;
			UniTaskExtensions.Forget(UpdatePatchDownProgress(bNeedWait: false, updateData.Rate, updateData.FileName, updateData.SpeedText, updateData.SizeCurrent, updateData.SizeTotal));
		}
		else
		{
			if (text != null)
			{
				text.SetText("", true);
			}
			if (texture != null)
			{
				texture.SetFillAmount(0f);
			}
			if (text2 != null)
			{
				text2.SetText("", true);
			}
			if (text3 != null)
			{
				text3.SetText("", true);
			}
		}
	}
}
