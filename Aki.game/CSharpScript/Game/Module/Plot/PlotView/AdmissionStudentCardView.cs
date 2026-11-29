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

namespace CSharpScript.Game.Module.Plot.PlotView;

public class AdmissionStudentCardView : UiViewBase
{
	private static class EChildComponent
	{
		public const int Caption = 0;

		public const int TitleTxt = 1;

		public const int IconTexture = 2;

		public const int RoleNameTxt = 3;

		public const int AcademyTxt = 4;

		public const int BirthdayTxt = 5;

		public const int AddressTxt = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdmissionStudentCardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Expected Obj, but got Unknown
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdmissionStudentCardView CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals10.Caption = new PopupCaptionItem();
					list.Add(CS_0024_003C_003E8__locals10.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals10.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals10.CloseMe();
					});
					string worldStateString = WorldModel.Instance.GetWorldStateString("3_0入学拍照头像");
					if (!string.IsNullOrEmpty(worldStateString))
					{
						string stringConfig = ConfigCommonParamById.GetStringConfig((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? (worldStateString + "_M") : (worldStateString + "_F"));
						if (!string.IsNullOrEmpty(stringConfig))
						{
							AdmissionStudentCardView admissionStudentCardView = CS_0024_003C_003E8__locals10;
							CustomPromise texturePromise = new CustomPromise();
							list.Add(texturePromise.Promise);
							ResourceSystem.Instance.LoadAsync<UTexture2D>(stringConfig, (Action<UTexture2D, string>)((UTexture2D? texture, string _) =>
							{
								if (texture != null)
								{
									((UUITextureBase)admissionStudentCardView.GetTexture(2)).SetTexture((UTexture)(object)texture);
								}
								texturePromise.SetResult();
							}), 100, "js_undefined");
						}
					}
					string worldStateString2 = WorldModel.Instance.GetWorldStateString("3_0入学联系地址");
					string text = ((!string.IsNullOrEmpty(worldStateString2)) ? ConfigCommonParamById.GetStringConfig(worldStateString2) : null);
					if (!string.IsNullOrEmpty(text))
					{
						CS_0024_003C_003E8__locals10.GetText(6).ShowTextNew(text);
					}
					int birthday = PersonalModel.Instance.GetBirthday();
					if (birthday > 0)
					{
						int date = birthday / 100;
						int date2 = birthday % 100;
						string birthLocalText = PersonalConfig.Instance.GetBirthLocalText(date, EBirthDateType.MONTH);
						string birthLocalText2 = PersonalConfig.Instance.GetBirthLocalText(date2, EBirthDateType.DAY);
						LguiUtil.Instance.SetLocalText(CS_0024_003C_003E8__locals10.GetText(5), "BirthDay", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { birthLocalText, birthLocalText2 }));
					}
					else
					{
						CS_0024_003C_003E8__locals10.GetText(5).ShowTextNew("StudentCard_Birthday_Unknow");
					}
					string playerName = PlayerInfoModel.Instance.GetPlayerName();
					CS_0024_003C_003E8__locals10.GetText(3).SetText(playerName, true);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private const string VAR_TEXTURE = "3_0入学拍照头像";

	private const string VAR_ADDRESS = "3_0入学联系地址";

	private const string FEMALE = "_F";

	private const string MALE = "_M";

	private const string UNKNOWN_BIRTHDAY = "StudentCard_Birthday_Unknow";

	private PopupCaptionItem? Caption;

	public AdmissionStudentCardView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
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
}
