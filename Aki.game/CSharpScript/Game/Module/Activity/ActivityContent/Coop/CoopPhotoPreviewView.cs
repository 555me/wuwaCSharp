using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopPhotoPreviewView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CoopPhotoPreviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CoopPhotoPreviewView coopPhotoPreviewView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					coopPhotoPreviewView.CaptionItem = new PopupCaptionItem();
					UniTask val = coopPhotoPreviewView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)coopPhotoPreviewView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				coopPhotoPreviewView.CaptionItem.SetCloseCallBack(coopPhotoPreviewView.OnCloseClick);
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

	private CoopActivityData? ActData;

	private int RoleId;

	private long TimeStamp;

	private PopupCaptionItem? CaptionItem;

	public new CoopPhotoPreviewViewParams? OpenParam => base.OpenParam as CoopPhotoPreviewViewParams;

	public CoopPhotoPreviewView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnBeforeCreate()
	{
		ActData = OpenParam.ActivityData;
		RoleId = OpenParam.RoleId;
		TimeStamp = ActData?.GetRoleMaxLevelTimeStamp(RoleId) ?? 0;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopRoleConfigByRoleId = CoopConfig.Instance.GetCoopRoleConfigByRoleId(RoleId);
		object obj;
		CoopRole valueOrDefault;
		if (PlayerInfoModel.Instance.GetPlayerGender() != EPlayerGender.Male)
		{
			if (!coopRoleConfigByRoleId.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = coopRoleConfigByRoleId.GetValueOrDefault();
				obj = valueOrDefault.BigPhotoPathF;
			}
			if (obj == null)
			{
				obj = "";
			}
		}
		else
		{
			if (!coopRoleConfigByRoleId.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = coopRoleConfigByRoleId.GetValueOrDefault();
				obj = valueOrDefault.BigPhotoPathM;
			}
			if (obj == null)
			{
				obj = "";
			}
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			SetTextureByPath(text, GetTexture(1));
		}
		DateTime dataFromTimeStamp = TimeUtil.Instance.GetDataFromTimeStamp(TimeStamp);
		string birthLocalText = PersonalConfig.Instance.GetBirthLocalText(dataFromTimeStamp.Month, EBirthDateType.MONTH);
		string birthLocalText2 = PersonalConfig.Instance.GetBirthLocalText(dataFromTimeStamp.Day, EBirthDateType.DAY);
		string textContentIdById = TextConfig.Instance.GetTextContentIdById("BirthDay");
		string multiText = TextConfig.Instance.GetMultiText(textContentIdById, birthLocalText, birthLocalText2);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "Coop_Role_Photo", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { dataFromTimeStamp.Year, multiText }));
	}

	private void OnCloseClick()
	{
		CloseMe();
	}
}
