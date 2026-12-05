using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeShopDetail : UiPanelBase
{
	private static class ERoguelikeShopDefine
	{
		public const int TxtName = 0;

		public const int TxtHave = 1;

		public const int TxtType = 2;

		public const int TxtDesc = 3;

		public const int PanelAttr = 4;

		public const int AttrItem = 5;

		public const int PanelCost = 6;

		public const int BtnConfirm = 7;

		public const int TextureCurrencyIcon = 8;

		public const int TxtCurrencyCurPrice = 9;

		public const int TxtCurrencyOriginPrice = 10;

		public const int ElementLayout = 11;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefresh_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass7_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0249: Unknown result type (might be due to invalid IL or missing references)
				//IL_024e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0256: Unknown result type (might be due to invalid IL or missing references)
				//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
				//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Invalid comparison between Unknown and I4
				//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
				//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
				//IL_0312: Unknown result type (might be due to invalid IL or missing references)
				//IL_0317: Unknown result type (might be due to invalid IL or missing references)
				//IL_0322: Unknown result type (might be due to invalid IL or missing references)
				//IL_0327: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				//IL_007f: Unknown result type (might be due to invalid IL or missing references)
				//IL_037b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0385: Expected I4, but got Unknown
				//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
				//IL_010a: Unknown result type (might be due to invalid IL or missing references)
				//IL_010f: Unknown result type (might be due to invalid IL or missing references)
				//IL_020b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0210: Unknown result type (might be due to invalid IL or missing references)
				//IL_0214: Unknown result type (might be due to invalid IL or missing references)
				//IL_0219: Unknown result type (might be due to invalid IL or missing references)
				//IL_022e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0230: Unknown result type (might be due to invalid IL or missing references)
				//IL_048c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0491: Unknown result type (might be due to invalid IL or missing references)
				//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
				//IL_058a: Unknown result type (might be due to invalid IL or missing references)
				//IL_058f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0593: Unknown result type (might be due to invalid IL or missing references)
				//IL_0598: Unknown result type (might be due to invalid IL or missing references)
				//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_05af: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass7_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0265;
					}
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_05e1;
					}
					if ((int)obj.data.RoguelikeGainDataType.GetValueOrDefault() != 1)
					{
						Nullable rogueBuffConfig = RoguelikeConfig.Instance.GetRogueBuffConfig(obj.data.ConfigId);
						LguiUtil instance = LguiUtil.Instance;
						UUIText? text = obj._003C_003E4__this.GetText(0);
						RogueBuffPool value = rogueBuffConfig.Value;
						instance.SetLocalTextNew(text, value.BuffName);
						LguiUtil instance2 = LguiUtil.Instance;
						UUIText? text2 = obj._003C_003E4__this.GetText(3);
						value = rogueBuffConfig.Value;
						string buffDesc = value.BuffDesc;
						value = rogueBuffConfig.Value;
						instance2.SetLocalTextNew(text2, buffDesc, value.BuffDescParam());
						obj._003C_003E4__this.GetItem(4).SetUIActive(false);
						goto IL_0347;
					}
					Nullable roguePhantomConfig = RoguelikeConfig.Instance.GetRoguePhantomConfig(obj.data.ConfigId);
					LguiUtil instance3 = LguiUtil.Instance;
					UUIText? text3 = obj._003C_003E4__this.GetText(0);
					RoguePokemon value2 = roguePhantomConfig.Value;
					instance3.SetLocalTextNew(text3, value2.PokemonName);
					PhantomBattleConfig instance4 = PhantomBattleConfig.Instance;
					value2 = roguePhantomConfig.Value;
					Nullable phantomItemById = instance4.GetPhantomItemById(value2.PhantomItem);
					UniTask val2;
					if (!phantomItemById.HasValue)
					{
						result = true;
					}
					else
					{
						PhantomBattleConfig instance5 = PhantomBattleConfig.Instance;
						PhantomItem value3 = phantomItemById.Value;
						Nullable phantomSkillBySkillId = instance5.GetPhantomSkillBySkillId(value3.SkillId);
						if (phantomSkillBySkillId.HasValue)
						{
							PhantomBattleConfig instance6 = PhantomBattleConfig.Instance;
							value3 = phantomItemById.Value;
							int skillId = value3.SkillId;
							value2 = roguePhantomConfig.Value;
							string[] phantomSkillDescExByPhantomSkillIdAndQuality = instance6.GetPhantomSkillDescExByPhantomSkillIdAndQuality(skillId, value2.Quality);
							LguiUtil instance7 = LguiUtil.Instance;
							UUIText? text4 = obj._003C_003E4__this.GetText(3);
							PhantomSkill value4 = phantomSkillBySkillId.Value;
							instance7.SetLocalTextNew(text4, value4.DescriptionEx, phantomSkillDescExByPhantomSkillIdAndQuality);
							obj._003C_003E4__this.GetItem(4).SetUIActive(true);
							List<UniTask> list = new List<UniTask>();
							for (int i = 0; i < obj.data.AffixEntryList.Count; i++)
							{
								_ = obj.data.AffixEntryList[i];
								while (obj._003C_003E4__this.AttrItemList.Count <= i)
								{
									obj._003C_003E4__this.AttrItemList.Add(null);
								}
								if (obj._003C_003E4__this.AttrItemList[i] == null)
								{
									obj._003C_003E4__this.AttrItemList[i] = new RoguelikeShopAttrItem();
									list.Add(obj._003C_003E4__this.AttrItemList[i].CreateThenShowByActorAsync(((UActorComponent)LguiUtil.Instance.CopyItem(obj._003C_003E4__this.GetItem(5), (USceneComponent?)(object)obj._003C_003E4__this.GetItem(4))).GetOwner()));
								}
							}
							val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefresh_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_0265;
						}
						result = true;
					}
					goto end_IL_000e;
					IL_05e1:
					val.GetResult();
					goto IL_05e8;
					IL_05e8:
					result = true;
					goto end_IL_000e;
					IL_0347:
					LguiUtil.Instance.SetLocalTextNew(obj._003C_003E4__this.GetText(2), $"RoguelikeShopItemType{(int)obj.data.RoguelikeGainDataType.Value}");
					int num2 = ((!obj.data.IsDiscounted()) ? obj.data.OriginalPrice : obj.data.CurrentPrice.Value);
					Nullable rogueCurrencyConfig = RoguelikeConfig.Instance.GetRogueCurrencyConfig(obj.data.ShopItemCoinId);
					int roguelikeCurrency = RoguelikeModel.Instance.GetRoguelikeCurrency(obj.data.ShopItemCoinId);
					if (obj.data.IsDiscounted())
					{
						LguiUtil.Instance.SetLocalTextNew(obj._003C_003E4__this.GetText(10), "RogueShopOriginPriceDiscount", new _003C_003Ez__ReadOnlySingleElementList<object>(obj.data.OriginalPrice.ToString()));
					}
					else
					{
						obj._003C_003E4__this.GetText(10).SetText("", true);
					}
					obj._003C_003E4__this.GetText(9).SetText(num2.ToString(), true);
					((UUIItem)obj._003C_003E4__this.GetText(9)).useChangeColor = roguelikeCurrency < num2;
					RoguelikeShopDetail roguelikeShopDetail = obj._003C_003E4__this;
					object obj2;
					if (!rogueCurrencyConfig.HasValue)
					{
						obj2 = null;
					}
					else
					{
						RogueCurrency valueOrDefault = rogueCurrencyConfig.GetValueOrDefault();
						obj2 = valueOrDefault.IconSmall;
					}
					if (obj2 == null)
					{
						obj2 = "";
					}
					roguelikeShopDetail.SetTextureByPath((string)obj2, obj._003C_003E4__this.GetTexture(8));
					obj._003C_003E4__this.GetItem(6).SetUIActive(obj.data.IsSell != true);
					((ULGUIBehaviour)obj._003C_003E4__this.GetButton(7)).RootUIComp.Get().SetUIActive(obj.data.IsSell != true);
					List<ElementInfo> sortElementInfoArrayByCount = obj.data.GetSortElementInfoArrayByCount();
					if (sortElementInfoArrayByCount.Count > 0)
					{
						ElementInfo elementInfo = sortElementInfoArrayByCount[0];
						List<int> list2 = new List<int>();
						for (int j = 0; j < elementInfo.Count; j++)
						{
							list2.Add(elementInfo.ElementId);
						}
						if (obj._003C_003E4__this.GenericLayout != null)
						{
							val2 = obj._003C_003E4__this.GenericLayout.RefreshByDataAsync(list2);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefresh_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_05e1;
						}
					}
					goto IL_05e8;
					IL_0265:
					val.GetResult();
					for (int k = 0; k < obj.data.AffixEntryList.Count; k++)
					{
						AffixEntry data = obj.data.AffixEntryList[k];
						obj._003C_003E4__this.AttrItemList[k].Update(data);
					}
					goto IL_0347;
					end_IL_000e:;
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

		public RogueGainEntry data;

		public RoguelikeShopDetail _003C_003E4__this;

		[AsyncStateMachine(typeof(_003C_003CRefresh_003Eb__0_003Ed))]
		internal UniTask<bool> _003CRefresh_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private readonly List<RoguelikeShopAttrItem> AttrItemList = new List<RoguelikeShopAttrItem>();

	private GenericLayout<CommonElementItem, int>? GenericLayout;

	private readonly Func<CommonElementItem> CreateElement = () => new CommonElementItem();

	private readonly Action OnBtnConfirm = () =>
	{
		RoguelikeController.Instance.RogueChooseDataResultRequest(EPerkType.Shop);
	};

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, OnBtnConfirm);
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GenericLayout = new GenericLayout<CommonElementItem, int>((UUILayoutBase)(object)GetHorizontalLayout(11), CreateElement);
	}

	public void Refresh(RogueGainEntry data)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals3.data = data;
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		AsyncTask task = new AsyncTask("RoguelikeShopDetail.Refresh", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass7_0._003C_003CRefresh_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass7_0._003C_003CRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass7_0._003C_003CRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		TaskSystem.Instance.AddTask(task);
		UniTaskExtensions.Forget<bool>(TaskSystem.Instance.Run());
	}
}
