using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopDetailInfoItem : UiPanelBase
{
	private class EItemDefine
	{
		public const int Title = 0;

		public const int Level = 1;

		public const int BtnFunctionA = 2;

		public const int AttrInfoScroll = 3;

		public const int TxtDesc = 4;

		public const int PanelAttrItemLayout = 5;

		public const int BuildingAttrItem = 6;

		public const int CG = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadMaterial_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBuildingDevelopDetailInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Expected Obj, but got Unknown
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBuildingDevelopDetailInfoItem trapDefenseBuildingDevelopDetailInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a4;
				}
				TrapDefenseBuildingDevelopDetailInfoItem trapDefenseBuildingDevelopDetailInfoItem2 = _003C_003E4__this;
				trapDefenseBuildingDevelopDetailInfoItem.CancelLoad();
				string resourcePath = UiResourceConfig.Instance.GetResourcePath("M_VideoTextureMat_RectClip");
				if (!UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName().Contains("Vulkan"))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("GetRHIName()", UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName());
					buffer[1] = ("SupportVulkan()", UKuroRenderingRuntimeBPPluginBPLibrary.SupportVulkan());
					instance.Info((ELogModule)202, (ELogAuthor)48, "switch material to M_VideoTextureMat_RectClip", (ReadOnlySpan<(string, object)>)buffer);
					UniTaskCompletionSource loadPromise = new UniTaskCompletionSource();
					trapDefenseBuildingDevelopDetailInfoItem.HandleId = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(resourcePath, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
					{
						((UUIBatchGeometryRenderable)trapDefenseBuildingDevelopDetailInfoItem2.GetTexture(7)).SetCustomUIMaterial(material);
						loadPromise.TrySetResult();
					}), (EResourceLoadPriority)102, "Ui.TrapDefenseUi");
					UniTask task = loadPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadMaterial_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_01a4;
				}
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("GetRHIName()", UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName());
				buffer2[1] = ("SupportVulkan()", UKuroRenderingRuntimeBPPluginBPLibrary.SupportVulkan());
				instance2.Info((ELogModule)202, (ELogAuthor)48, "[not] switch material to M_VideoTextureMat_RectClip_InvY", (ReadOnlySpan<(string, object)>)buffer2);
				goto end_IL_000e;
				IL_01a4:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBuildingDevelopDetailInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Invalid comparison between Unknown and I4
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBuildingDevelopDetailInfoItem trapDefenseBuildingDevelopDetailInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if ((int)Info.Instance.PlatformType != 2)
					{
						goto IL_0079;
					}
					UniTask val = trapDefenseBuildingDevelopDetailInfoItem.LoadMaterial();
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
				goto IL_0079;
				IL_0079:
				trapDefenseBuildingDevelopDetailInfoItem.MediaPlayer = new MediaPlayer(trapDefenseBuildingDevelopDetailInfoItem.GetTexture(7));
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

	protected GenericLayout<TrapDefenseBuildingDevelopAttrItem, ITrapDefenseBuildingDevelopAttrInfo> Layout;

	protected TrapDefenseBuildingDevelopItemData Data;

	private MediaPlayer MediaPlayer;

	private int HandleId = -1;

	protected bool IsNeedResetBtn;

	public TrapDefenseBuildingDevelopDetailInfoItem(bool IsNeedResetBtn)
	{
		this.IsNeedResetBtn = IsNeedResetBtn;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickedReset));
		BtnBindInfo = list2;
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(IsNeedResetBtn);
		}
		Layout = new GenericLayout<TrapDefenseBuildingDevelopAttrItem, ITrapDefenseBuildingDevelopAttrInfo>((UUILayoutBase)(object)GetVerticalLayout(5), InitGridItem);
	}

	protected override void OnBeforeDestroy()
	{
		Layout = null;
		MediaPlayer?.Clear();
		MediaPlayer = null;
		CancelLoad();
	}

	[AsyncStateMachine(typeof(_003CLoadMaterial_003Ed__11))]
	private UniTask LoadMaterial()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMaterial_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMaterial_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelLoad()
	{
		if (HandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(HandleId);
			HandleId = -1;
		}
	}

	public void UpdateDetail(TrapDefenseBuildingDevelopItemData data)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = data != Data;
		Data = data;
		bool uIActive = IsNeedResetBtn && data.GetLevel() > 1;
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.GetName());
		var (textStringId, args) = data.GetDesc();
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId, args);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "TowerDefense_BuildingLv_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(data.GetLevel()));
		var (videoName, videoPath) = data.GetVideo();
		if (flag)
		{
			MediaPlayer.PlayVideo(videoName, videoPath, isLooping: true);
		}
		RefreshAttrList();
		EventSystem.Instance.Emit(EEventName.TrapDefenseBuildingDevelopDetailInfoItemUpdate, IsNeedResetBtn);
	}

	protected void RefreshAttrList()
	{
		List<ITrapDefenseBuildingDevelopAttrInfo> attrItem = Data.GetAttrItem();
		Layout.RefreshByData(attrItem, null, playGridAnim: true);
	}

	private void OnClickedReset()
	{
		if (IsNeedResetBtn)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.TrapDefenseOrganReset);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				TrapDefenseController.Instance.RequestTrapDefenseDevelopResetOne(Data.Id);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private TrapDefenseBuildingDevelopAttrItem InitGridItem()
	{
		return new TrapDefenseBuildingDevelopAttrItem();
	}
}
