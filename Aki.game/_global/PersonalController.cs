using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Extensions;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class PersonalController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestModifyName_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public string name;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Invalid comparison between Unknown and I4
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Invalid comparison between Unknown and I4
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ErrorCode errorCode;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ModifyNameRequest val = ModifyNameRequest.Create();
					val.Name = name;
					val2 = Net.Instance.CallAsync((ERequestMessageId)27655, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestModifyName_003Ed__13>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ModifyNameResponse val3 = (ModifyNameResponse)val2.GetResult();
				if ((int)val3.ErrorCode == 0)
				{
					PersonalModel.Instance.SetModifyNameInfo(val3.LastModifyNameTime, val3.ModifyName);
				}
				else if ((int)val3.ErrorCode == 14 || (int)val3.ErrorCode == 200019)
				{
					ScrollingTipsController.Instance.ShowTipsById("NotElegantName");
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 27101);
				}
				errorCode = val3.ErrorCode;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(errorCode);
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
	private struct _003CRequestModifySignature_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public string sign;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Invalid comparison between Unknown and I4
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Invalid comparison between Unknown and I4
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ErrorCode errorCode;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ModifySignatureRequest val = ModifySignatureRequest.Create();
					val.Signature = sign;
					val2 = Net.Instance.CallAsync((ERequestMessageId)27790, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestModifySignature_003Ed__11>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ModifySignatureResponse val3 = (ModifySignatureResponse)val2.GetResult();
				if ((int)val3.ErrorCode == 0)
				{
					PersonalModel.Instance.SetSignature(sign);
				}
				else if ((int)val3.ErrorCode == 14 || (int)val3.ErrorCode == 200019)
				{
					ScrollingTipsController.Instance.ShowTipsById("NotElegantName");
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 18865);
				}
				errorCode = val3.ErrorCode;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(errorCode);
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
	private struct _003CSendRoleShowListUpdateRequestAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<int> roleList;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoleShowListUpdateRequest val = RoleShowListUpdateRequest.Create();
					val.RoleList.AddRange((IEnumerable<int>)roleList);
					val2 = Net.Instance.CallAsync((ERequestMessageId)15938, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendRoleShowListUpdateRequestAsync_003Ed__7>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleShowListUpdateResponse val3 = (RoleShowListUpdateResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode == 0)
				{
					PersonalModel.Instance.UpdateRoleShowList(roleList.ToArray());
					result = true;
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 27565);
					result = false;
				}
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

	private static PersonalController? _Instance;

	public static PersonalController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFunctionOpenSet);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, PlayerTitleRequest);
		EventSystem.Instance.Add(EEventName.BattleViewActiveSequenceFinish, (Action)ShowTitleGetView);
		EventSystem.Instance.Add(EEventName.OnPlayerTitleUnlock, (Action)ShowTitleGetView);
		EventSystem.Instance.Add<FArrayBuffer>(EEventName.TsSyncHeadInfo, TsSyncHeadInfo);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenSet, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenSet));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(PlayerTitleRequest));
		EventSystem.Instance.Remove(EEventName.BattleViewActiveSequenceFinish, (Action)ShowTitleGetView);
		EventSystem.Instance.Remove(EEventName.OnPlayerTitleUnlock, (Action)ShowTitleGetView);
		EventSystem.Instance.Remove(EEventName.TsSyncHeadInfo, (Delegate)new Action<FArrayBuffer>(TsSyncHeadInfo));
	}

	private void OnLoadingNetDataDone()
	{
		PlayerHeadRequest();
	}

	private void PlayerHeadRequest()
	{
		PlayerHeadRequest val = PlayerHeadRequest.Create();
		Net.Instance.Call((ERequestMessageId)17806, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PlayerHeadResponse val2 = (PlayerHeadResponse)msg;
			if (val2 != null)
			{
				int[] array = new int[val2.PlayerHeadIds.Count];
				val2.PlayerHeadIds.CopyTo(array, 0);
				PersonalModel.Instance.InitPlayerHeadData(array);
			}
		}), 0);
	}

	public void SendBirthdayInitRequest(int birthday)
	{
		BirthdayInitRequest val = BirthdayInitRequest.Create();
		val.Birthday = birthday;
		Net.Instance.Call((ERequestMessageId)25236, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			BirthdayInitResponse val2 = (BirthdayInitResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					PersonalModel.Instance.SetBirthday(birthday);
					BirthdayModel.Instance.ResetBirthday();
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20352);
				}
			}
		}), 0);
	}

	public void SendBirthdayShowSetRequest(bool display)
	{
		BirthdayShowSetRequest val = BirthdayShowSetRequest.Create();
		val.DisPlay = display;
		Net.Instance.Call((ERequestMessageId)28508, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			BirthdayShowSetResponse val2 = (BirthdayShowSetResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					PersonalModel.Instance.SetBirthdayDisplay(display);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16850);
				}
			}
		}), 0);
	}

	public void SendRoleShowListUpdateRequest(List<int> roleList)
	{
		RoleShowListUpdateRequest val = RoleShowListUpdateRequest.Create();
		val.RoleList.AddRange((IEnumerable<int>)roleList);
		Net.Instance.Call((ERequestMessageId)15938, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			RoleShowListUpdateResponse val2 = (RoleShowListUpdateResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					PersonalModel.Instance.UpdateRoleShowList(roleList.ToArray());
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27565);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CSendRoleShowListUpdateRequestAsync_003Ed__7))]
	public UniTask<bool> SendRoleShowListUpdateRequestAsync(List<int> roleList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSendRoleShowListUpdateRequestAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.roleList = roleList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendRoleShowListUpdateRequestAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendChangeCardRequest(int cardId)
	{
		ChangeCardRequest val = ChangeCardRequest.Create();
		val.CardId = cardId;
		Net.Instance.Call((ERequestMessageId)27541, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			ChangeCardResponse val2 = (ChangeCardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					PersonalModel.Instance.SetCurCardId(cardId);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25227);
				}
			}
		}), 0);
	}

	public void SendReadCardRequest(int cardId)
	{
		ReadCardRequest val = ReadCardRequest.Create();
		val.CardId = cardId;
		Net.Instance.Call((ERequestMessageId)26893, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			ReadCardResponse val2 = (ReadCardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					PersonalModel.Instance.UpdateCardUnlockList(cardId, isRead: true);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24698);
				}
			}
		}), 0);
	}

	public void SendModifySignatureRequest(string sign)
	{
		ModifySignatureRequest val = ModifySignatureRequest.Create();
		val.Signature = sign;
		Net.Instance.Call((ERequestMessageId)27790, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Invalid comparison between Unknown and I4
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Invalid comparison between Unknown and I4
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			ModifySignatureResponse val2 = (ModifySignatureResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					PersonalModel.Instance.SetSignature(sign);
				}
				else if ((int)val2.ErrorCode == 14 || (int)val2.ErrorCode == 200019)
				{
					ScrollingTipsController.Instance.ShowTipsById("NotElegantName");
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18865);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestModifySignature_003Ed__11))]
	public UniTask<ErrorCode> RequestModifySignature(string sign)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestModifySignature_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj.sign = sign;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestModifySignature_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendChangeHeadPhotoRequest(int headPhotoId)
	{
		ChangeHeadPhotoRequest val = ChangeHeadPhotoRequest.Create();
		val.HeadPhotoId = headPhotoId;
		Net.Instance.Call((ERequestMessageId)17662, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			ChangeHeadPhotoResponse val2 = (ChangeHeadPhotoResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					PersonalModel.Instance.SetHeadPhotoId(headPhotoId);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27101);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestModifyName_003Ed__13))]
	public UniTask<ErrorCode> RequestModifyName(string name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestModifyName_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestModifyName_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckCardIsUsing(int cardId)
	{
		return PersonalModel.Instance.GetCurCardId() == cardId;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)20091, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			UnlockCardNotify val = (UnlockCardNotify)msg;
			PersonalModel.Instance.AddCardUnlockList(val.CardId, isRead: false);
		}));
		Net.Instance.Register((ENotifyMessageId)19421, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			HeadIdUpdateNotify val = (HeadIdUpdateNotify)msg;
			PersonalModel.Instance.SetHeadPhotoId(val.HeadId);
		}));
		Net.Instance.Register((ENotifyMessageId)25652, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleShowListUpdateNotify val = (RoleShowListUpdateNotify)msg;
			PersonalModel.Instance.SetRoleShowList((IReadOnlyList<RoleShowEntry>)val.RoleShowList);
		}));
		Net.Instance.Register((ENotifyMessageId)16356, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			SignatureUpdateNotify val = (SignatureUpdateNotify)msg;
			PersonalModel.Instance.SetSignature(val.Signature);
		}));
		Net.Instance.Register((ENotifyMessageId)24712, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			NameModifyNotify val = (NameModifyNotify)msg;
			PlayerInfoModel.Instance.SetPlayerName(val.Name);
			PersonalModel.Instance.SetModifyNameInfo(val.LastModifyNameTime, string.Empty);
		}));
		Net.Instance.Register((ENotifyMessageId)27749, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			PlayerHeadAddNotify val = (PlayerHeadAddNotify)msg;
			int[] array = new int[val.AddPlayerHeadIds.Count];
			val.AddPlayerHeadIds.CopyTo(array, 0);
			PersonalModel.Instance.UpdatePlayerHeadData(array);
		}));
		Net.Instance.Register((ENotifyMessageId)17507, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			DressPlayerTitleUpdateNotify val = (DressPlayerTitleUpdateNotify)msg;
			PersonalModel.Instance.SetDressedPlayerTitle(val.PlayerTitleId, val.PlayerTitleExtraParam);
		}));
		Net.Instance.Register((ENotifyMessageId)21818, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			PlayerTitleUpdateNotify val = (PlayerTitleUpdateNotify)msg;
			PlayerTitleInfo[] array = new PlayerTitleInfo[val.PlayerTitleInfos.Count];
			val.PlayerTitleInfos.CopyTo(array, 0);
			PersonalModel.Instance.UpdateUnDressedPlayerTitleList(array);
		}));
		Net.Instance.Register((ENotifyMessageId)25635, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			PlayerTitleInfoUpdateNotify val = (PlayerTitleInfoUpdateNotify)msg;
			PlayerTitleInfo[] array = new PlayerTitleInfo[val.PlayerTitleInfo.Count];
			val.PlayerTitleInfo.CopyTo(array, 0);
			PlayerTitleLimitInfo[] array2 = new PlayerTitleLimitInfo[val.PlayerTitleLimitInfos.Count];
			val.PlayerTitleLimitInfos.CopyTo(array2, 0);
			PersonalModel.Instance.InitPlayerTitleData(array, array2);
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)20091);
		Net.Instance.UnRegister((ENotifyMessageId)19421);
		Net.Instance.UnRegister((ENotifyMessageId)25652);
		Net.Instance.UnRegister((ENotifyMessageId)16356);
		Net.Instance.UnRegister((ENotifyMessageId)24712);
		Net.Instance.UnRegister((ENotifyMessageId)27749);
		Net.Instance.UnRegister((ENotifyMessageId)17507);
		Net.Instance.UnRegister((ENotifyMessageId)21818);
		Net.Instance.UnRegister((ENotifyMessageId)25635);
	}

	private void OnFunctionOpenSet(EFunctionType id, bool isOpen)
	{
		PlayerTitleRequest(id, isOpen);
	}

	private void PlayerTitleRequest(EFunctionType id, bool isOpen)
	{
		if (id != EFunctionType.PlayerTitle || !isOpen)
		{
			return;
		}
		PlayerTitleRequest val = PlayerTitleRequest.Create();
		Net.Instance.Call((ERequestMessageId)25052, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PlayerTitleResponse val2 = (PlayerTitleResponse)msg;
			if (val2 != null)
			{
				PlayerTitleInfo[] array = new PlayerTitleInfo[val2.PlayerTitleInfo.Count];
				val2.PlayerTitleInfo.CopyTo(array, 0);
				PlayerTitleLimitInfo[] array2 = new PlayerTitleLimitInfo[val2.PlayerTitleLimitInfos.Count];
				val2.PlayerTitleLimitInfos.CopyTo(array2, 0);
				PersonalModel.Instance.InitPlayerTitleData(array, array2);
			}
		}), 0);
	}

	public void SendChangePlayerTitleRequest(int playerTitleId)
	{
		ChangePlayerTitleRequest val = ChangePlayerTitleRequest.Create();
		val.PlayerTitleId = playerTitleId;
		Net.Instance.Call((ERequestMessageId)24573, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ChangePlayerTitleResponse val2 = (ChangePlayerTitleResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27392);
			}
		}), 0);
	}

	private void ShowTitleGetView()
	{
		TryOpenTitleGetView();
	}

	public void TryOpenTitleGetView()
	{
		List<PersonalPlayerTitleData> currentNewUnLockTitleArray = PersonalModel.Instance.CurrentNewUnLockTitleArray;
		while (currentNewUnLockTitleArray.Count > 0)
		{
			PersonalPlayerTitleData param = currentNewUnLockTitleArray[0];
			currentNewUnLockTitleArray.RemoveAt(0);
			UiManager.Instance.OpenView(EUiViewName.PersonalPlayerTitleUnLockTipsView, param);
		}
	}

	private void TsSyncHeadInfo(FArrayBuffer buffer)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PlayerHeadResponse val = new PlayerHeadResponse();
		MessageExtensions.MergeFrom((IMessage)(object)val, ArrayBufferExtension.ToByteArray(buffer));
		if (val != null)
		{
			int[] array = new int[val.PlayerHeadIds.Count];
			val.PlayerHeadIds.CopyTo(array, 0);
			PersonalModel.Instance.InitPlayerHeadData(array);
		}
	}

	public static PersonalController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new PersonalController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PersonalController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
