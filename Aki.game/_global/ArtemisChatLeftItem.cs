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

public class ArtemisChatLeftItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtTime = 0;

		public const int TextureHead = 1;

		public const int TxtPlayerName = 2;

		public const int PnlChatContent = 3;

		public const int TxtChat = 4;

		public const int SpriteIconState = 5;

		public const int TextureChatEmote = 6;

		public const int PnlInput = 7;

		public const int BtnPic = 8;

		public const int TextPic = 9;

		public const int TextMosaicSprite = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshPlayerTextureCustomMaterial_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isLock;

		public ArtemisChatLeftItem _003C_003E4__this;

		public string picturePath;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisChatLeftItem artemisChatLeftItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (isLock)
					{
						string text = UiResourceConfig.Instance?.GetResourcePath("MI_GlitchAimisPhoto");
						if (!string.IsNullOrEmpty(text))
						{
							UniTask val = artemisChatLeftItem.SetTextureCustomMaterialAsync(text, artemisChatLeftItem.GetTexture(9));
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPlayerTextureCustomMaterial_003Ed__11>(ref val2, ref this);
								return;
							}
							goto IL_0099;
						}
					}
					else
					{
						UUITexture? texture = artemisChatLeftItem.GetTexture(9);
						if (texture != null)
						{
							((UUIBatchGeometryRenderable)texture).SetCustomUIMaterial((UMaterialInterface)null);
						}
					}
					goto IL_00b6;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0099;
				IL_00b6:
				artemisChatLeftItem.CheckPathSetTexture(picturePath, 9);
				goto end_IL_000e;
				IL_0099:
				val2.GetResult();
				goto IL_00b6;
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

	private string? TexturePath;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUISizeControlByOther)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUITexture)),
			(10, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnClickPictureButton)) };
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(6);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (eventName == "Dele_M")
		{
			LoadTextMaterial(loadMaterial: false);
			UniTaskExtensions.Forget(RefreshPlayerTextureCustomMaterial(TexturePath, isLock: false));
		}
	}

	public void SetContent(IArtemisChatItemData data)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		string stringConfig = ConfigCommonParamById.GetStringConfig("ArtemisChatHeadIconPath");
		CheckPathSetTexture(stringConfig, 1);
		string stringConfig2 = ConfigCommonParamById.GetStringConfig("ArtemisChatHeadName");
		if (stringConfig2 != null && stringConfig2.Length > 0)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.ShowTextNew(stringConfig2);
			}
		}
		((ULGUIBehaviour)GetUiSizeControlByOther(3)).GetRootComponent().SetUIActive(data.Content.Length > 0);
		SetChatContent(data.Content);
		TexturePath = data.PicturePath;
		bool flag = data.PicturePath != null && data.PicturePath.Length > 0;
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		}
		if (data.IsLock)
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		}
		LoadTextMaterial(data.IsLock);
		UUISprite? sprite = GetSprite(10);
		if (sprite != null)
		{
			((UUIItem)sprite).SetAlpha((float)(data.IsShowEffect ? 1 : 0));
		}
		if (flag)
		{
			UniTaskExtensions.Forget(RefreshPlayerTextureCustomMaterial(TexturePath, data.IsShowEffect));
		}
	}

	private void SetChatContent(string content)
	{
		if (content != null && content.Length > 0)
		{
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.ShowTextNew(content);
			}
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				((UUIItem)text2).SetAlpha(1f);
			}
		}
	}

	private void CheckPathSetTexture(string? path, int componentIndex)
	{
		string path2 = ((path != null && path.Length > 0) ? path : null);
		TrySetTextureByPath(path2, GetTexture(componentIndex));
	}

	private void OnClickPictureButton()
	{
		if (!string.IsNullOrEmpty(TexturePath))
		{
			InfoDisplayModel.Instance.SetCurrentOpenInformationTexture(TexturePath);
			InfoDisplayController.Instance.OpenInfoDisplayImgView();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshPlayerTextureCustomMaterial_003Ed__11))]
	private UniTask RefreshPlayerTextureCustomMaterial(string? picturePath, bool isLock)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPlayerTextureCustomMaterial_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.picturePath = picturePath;
		obj.isLock = isLock;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPlayerTextureCustomMaterial_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void LoadTextMaterial(bool loadMaterial)
	{
		if (loadMaterial)
		{
			string text = UiResourceConfig.Instance?.GetResourcePath("MI_GlitchAimisText");
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			ResourceSystem.Instance.LoadAsync<UMaterialInterface>(text, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
			{
				UUIText? text3 = GetText(4);
				if (text3 != null)
				{
					((UUIBatchGeometryRenderable)text3).SetCustomUIMaterial(material);
				}
			}), (EResourceLoadPriority)102, MemoryTag);
		}
		else
		{
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				((UUIBatchGeometryRenderable)text2).SetCustomUIMaterial((UMaterialInterface)null);
			}
		}
	}

	public void PlayFixDoneLevelSequence()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName("Fix_Done");
	}
}
