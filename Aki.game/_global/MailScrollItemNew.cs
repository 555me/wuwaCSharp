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

public class MailScrollItemNew : UiPanelBase, IDynamicScrollItem<MailData>
{
	private enum EMailScrollItemComponents
	{
		SprIcon,
		Toggle,
		TxtMailTitle,
		SprStar,
		TxtPoster,
		TxtTime,
		RedDot,
		PnlContent,
		SprFavorite
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MailScrollItemNew _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MailScrollItemNew mailScrollItemNew = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mailScrollItemNew.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__22>(ref val2, ref this);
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
				UActorComponent componentByClass = ((AActor)mailScrollItemNew.RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass()));
				mailScrollItemNew.Toggle = (UUIExtendToggle)(object)((componentByClass is UUIExtendToggle) ? componentByClass : null);
				mailScrollItemNew.Toggle.OnStateChange.Add((Action<EToggleState>)mailScrollItemNew.OnExtendToggleStateChanged);
				mailScrollItemNew.BindFavoriteButton();
				mailScrollItemNew.IsInit = true;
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

	private const int DAY_GAP = 7;

	private UUIExtendToggle Toggle;

	private UUIButtonComponent FavoriteButton;

	private Action<int, MailData> OnSelectCallback;

	private Action<int, MailData> OnFavoriteClickCallback;

	private Func<int> GetSelectIndexFunction;

	public bool SelectTrigger;

	public bool IsInit;

	private int Index = -1;

	private MailData Data;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	public void Update(MailData data, int index)
	{
		Index = index;
		Data = data;
		if (SelectTrigger)
		{
			OnSelected(fireEvent: true);
			SelectTrigger = false;
		}
		else if (index == GetSelectIndexFunction?.Invoke())
		{
			OnSelected(fireEvent: false);
		}
		else
		{
			OnDeselected(fireEvent: false);
		}
		GetText(2).SetText(data.Title, true);
		GetText(4).SetText(data.Sender, true);
		int num = TimeUtil.Instance.CalculateMailDayGapByServerTime(data.Time);
		if (num > 7)
		{
			DateTime dataFromTimeStamp = TimeUtil.Instance.GetDataFromTimeStamp(data.Time);
			GetText(5).SetText($"{dataFromTimeStamp.Year}/{dataFromTimeStamp.Month}/{dataFromTimeStamp.Day}", true);
		}
		else if (num >= 1)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "Text_FriendOfflineSomeDay_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "Text_Today_Text");
		}
		GetItem(6).SetUIActive(!data.GetWasScanned());
		GetItem(3).SetUIActive(data.GetMailLevel() == 2);
		bool isFavorite = data.IsFavorite;
		((UUIItem)GetSprite(8)).SetUIActive(isFavorite);
		UUIButtonComponent favoriteButton = FavoriteButton;
		if (favoriteButton != null)
		{
			((UUISelectableComponent)favoriteButton).SetSelfInteractive(isFavorite);
		}
		if (!data.GetWasScanned() && data.GetAttachmentStatus() == EMailAttachment.AttachmentRemained)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_IconRewardA");
			SetSpriteByPath(resourcePath, GetSprite(0), setSize: false);
			GetItem(7).SetAlpha(1f);
		}
		else if (data.GetWasScanned() && data.GetAttachmentStatus() == EMailAttachment.AttachmentRemained)
		{
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_IconRewardA");
			SetSpriteByPath(resourcePath2, GetSprite(0), setSize: false);
			GetItem(7).SetAlpha(1f);
		}
		else if (data.GetWasScanned() && data.GetAttachmentStatus() == EMailAttachment.AttachmentPicked)
		{
			string resourcePath3 = UiResourceConfig.Instance.GetResourcePath("SP_IconRewardB");
			SetSpriteByPath(resourcePath3, GetSprite(0), setSize: false);
			GetItem(7).SetAlpha(0.4f);
		}
		else if (!data.GetWasScanned() && data.GetAttachmentStatus() == EMailAttachment.NoneAttachment)
		{
			string resourcePath4 = UiResourceConfig.Instance.GetResourcePath("SP_IconMailA");
			SetSpriteByPath(resourcePath4, GetSprite(0), setSize: false);
			GetItem(7).SetAlpha(1f);
		}
		else if (data.GetWasScanned() && data.GetAttachmentStatus() == EMailAttachment.NoneAttachment)
		{
			string resourcePath5 = UiResourceConfig.Instance.GetResourcePath("SP_IconMailB");
			SetSpriteByPath(resourcePath5, GetSprite(0), setSize: false);
			GetItem(7).SetAlpha(0.4f);
		}
	}

	public void BindSelectCall(Action<int, MailData> func)
	{
		OnSelectCallback = func;
	}

	public void BindGetSelectedIndexFunction(Func<int> func)
	{
		GetSelectIndexFunction = func;
	}

	public void BindFavoriteClickCall(Action<int, MailData> func)
	{
		OnFavoriteClickCallback = func;
	}

	public void OnSelected(bool fireEvent)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass()));
		((UUIExtendToggle)((componentByClass is UUIExtendToggle) ? componentByClass : null)).SetToggleState((EToggleState)1, fireEvent, false, false);
	}

	public void OnDeselected(bool fireEvent)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		SelectTrigger = false;
		UActorComponent componentByClass = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass()));
		((UUIExtendToggle)((componentByClass is UUIExtendToggle) ? componentByClass : null)).SetToggleState((EToggleState)0, fireEvent, false, false);
	}

	private void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			this?.OnSelectCallback(Index, Data);
		}
	}

	private void OnFavoriteButtonClick()
	{
		if (Data != null)
		{
			OnFavoriteClickCallback?.Invoke(Index, Data);
		}
	}

	private void BindFavoriteButton()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(8);
		if (sprite != null)
		{
			AActor owner = ((UActorComponent)sprite).GetOwner();
			AUIBaseActor val = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
			UActorComponent componentByClass = ((AActor)val).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()));
			FavoriteButton = (UUIButtonComponent)(object)((componentByClass is UUIButtonComponent) ? componentByClass : null);
			UUIButtonComponent favoriteButton = FavoriteButton;
			if (favoriteButton != null)
			{
				favoriteButton.OnClickCallBack.Bind((Action)OnFavoriteButtonClick);
			}
		}
	}

	public AUIBaseActor GetUsingItem(MailData data)
	{
		AActor owner = ((UActorComponent)GetRootItem()).GetOwner();
		return (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__22))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearItem()
	{
		UUIButtonComponent favoriteButton = FavoriteButton;
		if (favoriteButton != null)
		{
			((FScriptDelegate)favoriteButton.OnClickCallBack).Unbind();
		}
		((FMulticastScriptDelegate)Toggle.OnStateChange).Clear();
		OnSelectCallback = null;
		Destroy();
	}
}
