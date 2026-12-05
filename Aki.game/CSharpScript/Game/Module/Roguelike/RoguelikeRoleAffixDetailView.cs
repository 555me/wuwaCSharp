using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeRoleAffixDetailView : UiViewBase
{
	private class ERoguelikeRoleAffixDetailViewDefine
	{
		public const int CaptionItem = 0;

		public const int SpriteIcon = 1;

		public const int TxtName = 2;

		public const int TxtDesc = 3;

		public const int AffixLayout = 4;

		public const int ItemText = 5;

		public const int TxtClassify = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeRoleAffixDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeRoleAffixDetailView CS_0024_003C_003E8__locals15 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011a;
				}
				if (CS_0024_003C_003E8__locals15.OpenParam is IRoguelikeRoleAffixDetailViewParam viewParam)
				{
					CS_0024_003C_003E8__locals15.ViewParam = viewParam;
					CS_0024_003C_003E8__locals15.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals15.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals15.CloseMe();
					});
					CS_0024_003C_003E8__locals15.AffixLayout = new GenericLayout<RoguelikeRoleAffixDetailToggle, int>((UUILayoutBase)(object)CS_0024_003C_003E8__locals15.GetHorizontalLayout(4), CS_0024_003C_003E8__locals15.CreateItem);
					UniTask[] array = new UniTask[2];
					PopupCaptionItem captionItem = CS_0024_003C_003E8__locals15.CaptionItem;
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(0)).GetOwner();
					array[0] = captionItem.CreateThenShowByActorAsync((owner is AUIBaseActor) ? owner : null);
					array[1] = CS_0024_003C_003E8__locals15.AffixLayout.RefreshByDataAsync(CS_0024_003C_003E8__locals15.ViewParam.AffixIds);
					UniTask val2 = UniTask.WhenAll(array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_011a;
				}
				goto end_IL_000e;
				IL_011a:
				val.GetResult();
				CS_0024_003C_003E8__locals15.AffixLayout.SelectGridProxy(CS_0024_003C_003E8__locals15.ViewParam.Index);
				CS_0024_003C_003E8__locals15.RefreshDetail();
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

	private IRoguelikeRoleAffixDetailViewParam ViewParam;

	private PopupCaptionItem CaptionItem;

	private GenericLayout<RoguelikeRoleAffixDetailToggle, int> AffixLayout;

	public RoguelikeRoleAffixDetailView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	private void OnSelectAffix(int index)
	{
		AffixLayout?.SelectGridProxy(index);
		RefreshDetail();
	}

	private RoguelikeRoleAffixDetailToggle CreateItem()
	{
		return new RoguelikeRoleAffixDetailToggle
		{
			OnSelectCallback = OnSelectAffix
		};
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

	public void RefreshDetail()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		int selectedGridIndex = AffixLayout.GetSelectedGridIndex();
		if (selectedGridIndex < 0)
		{
			return;
		}
		int id = ViewParam.AffixIds[selectedGridIndex];
		Nullable rogueCharacterBuffConfig = RoguelikeConfig.Instance.GetRogueCharacterBuffConfig(id);
		if (!rogueCharacterBuffConfig.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		RogueCharacterBuff value = rogueCharacterBuffConfig.Value;
		instance.SetLocalTextNew(text, value.AffixTitle);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(3);
		value = rogueCharacterBuffConfig.Value;
		string affixDesc = value.AffixDesc;
		value = rogueCharacterBuffConfig.Value;
		instance2.SetLocalTextNew(text2, affixDesc, value.AffixDescParam());
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("RogueCharacterBuff_Type", (string)null);
		StringBuilder stringBuilder = new StringBuilder();
		value = rogueCharacterBuffConfig.Value;
		foreach (string item in value.AffixTypeListIter())
		{
			string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(item, (string)null);
			stringBuilder.Append(StringUtils.Format(localTextNew, new string[1] { localTextNew2 }));
		}
		value = rogueCharacterBuffConfig.Value;
		if (value.AffixTypeListLength > 0)
		{
			GetText(6).ShowTextNew(stringBuilder.ToString());
			((UUIItem)GetText(6)).SetUIActive(true);
		}
		else
		{
			((UUIItem)GetText(6)).SetUIActive(false);
		}
		value = rogueCharacterBuffConfig.Value;
		SetSpriteByPath(value.AffixIcon, GetSprite(1), setSize: false);
	}
}
