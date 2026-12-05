using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class MenuDetailPopViewItemView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadMaterial_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuDetailPopViewItemView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuDetailPopViewItemView menuDetailPopViewItemView = _003C_003E4__this;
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
				MenuDetailPopViewItemView menuDetailPopViewItemView2 = _003C_003E4__this;
				UniTaskCompletionSource loadPromise = new UniTaskCompletionSource();
				menuDetailPopViewItemView.CancelLoad();
				string resourcePath = UiResourceConfig.Instance.GetResourcePath("M_VideoTextureMat_RectClip");
				if (!UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName().Contains("Vulkan"))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("GetRHIName()", UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName());
					buffer[1] = ("SupportVulkan()", UKuroRenderingRuntimeBPPluginBPLibrary.SupportVulkan());
					instance.Info((ELogModule)202, (ELogAuthor)48, "switch material to M_VideoTextureMat_RectClip", (ReadOnlySpan<(string, object)>)buffer);
					menuDetailPopViewItemView.HandleId = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(resourcePath, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
					{
						((UUIBatchGeometryRenderable)menuDetailPopViewItemView2.TextureComponent).SetCustomUIMaterial(material);
						loadPromise.TrySetResult();
					}), 102, "Ui.SettingUi");
					UniTask task = loadPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadMaterial_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_01a4;
				}
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("GetRHIName()", UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName());
				buffer2[1] = ("SupportVulkan()", UKuroRenderingRuntimeBPPluginBPLibrary.SupportVulkan());
				instance2.Info((ELogModule)202, (ELogAuthor)48, "[not] switch material to M_VideoTextureMat_RectClip_InvY2", (ReadOnlySpan<(string, object)>)buffer2);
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

	private const string VIDEO_NAME = "MenuDetailPopViewItemPanel";

	private readonly UUIText? TextComponent;

	private readonly UUITexture? TextureComponent;

	private readonly Action<string, UUITexture> SetTextureHandler;

	private MediaPlayer? MediaPlayer;

	private int HandleId = -1;

	public MenuDetailPopViewItemView(UUIText? textComponent, UUITexture? textureComponent, Action<string, UUITexture> setTextureHandler)
	{
		TextComponent = textComponent;
		TextureComponent = textureComponent;
		SetTextureHandler = setTextureHandler;
	}

	public void RefreshByData(MenuDetailPopItemData data)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		UUIText textComponent = TextComponent;
		if (textComponent != null)
		{
			((UUIItem)textComponent).SetUIActive(data.Title.Length > 0);
		}
		if (textComponent != null && data.Title.Length > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(textComponent, data.Title);
		}
		if (data.ShowType == EMenuDetailItemShowType.Picture)
		{
			SetTextureHandler(data.ResourcePath, TextureComponent);
		}
		else
		{
			if (data.ShowType != EMenuDetailItemShowType.Video && data.ShowType != EMenuDetailItemShowType.WideVideo)
			{
				return;
			}
			MediaPlayer = MediaPlayer ?? new MediaPlayer(TextureComponent);
			if ((int)Info.Instance.PlatformType == 2)
			{
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(LoadMaterial(), (Action)(() =>
				{
					MediaPlayer?.PlayVideo("MenuDetailPopViewItemPanel", data.ResourcePath, isLooping: true);
				})));
			}
			else
			{
				MediaPlayer?.PlayVideo("MenuDetailPopViewItemPanel", data.ResourcePath, isLooping: true);
			}
		}
	}

	public void Clear()
	{
		MediaPlayer?.Clear();
		MediaPlayer = null;
		CancelLoad();
	}

	[AsyncStateMachine(typeof(_003CLoadMaterial_003Ed__9))]
	private UniTask LoadMaterial()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMaterial_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMaterial_003Ed__9>(ref obj);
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
}
