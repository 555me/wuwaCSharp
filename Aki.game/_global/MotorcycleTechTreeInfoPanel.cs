using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleTechTreeInfoPanel : UiPanelBase
{
	private class EMotorTechTreeInfoComponent
	{
		public const int TexSkillIcon = 0;

		public const int TxtName = 1;

		public const int SprTagIcon = 2;

		public const int SprTagBg = 3;

		public const int TxtTagName = 4;

		public const int TxtDesc = 5;

		public const int BtnConfirm = 6;

		public const int TxtCostNum = 7;

		public const int TexCostItemIcon = 8;

		public const int PnlVideo = 9;

		public const int TexVideo = 10;

		public const int PnlHint = 11;

		public const int PnlLockTips = 12;

		public const int PnlMaxTips = 13;

		public const int TogEachLevel = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadMaterial_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeInfoPanel _003C_003E4__this;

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
			MotorcycleTechTreeInfoPanel motorcycleTechTreeInfoPanel = _003C_003E4__this;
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
				MotorcycleTechTreeInfoPanel motorcycleTechTreeInfoPanel2 = _003C_003E4__this;
				UniTaskCompletionSource loadPromise = new UniTaskCompletionSource();
				motorcycleTechTreeInfoPanel.CancelLoad();
				string resourcePath = UiResourceConfig.Instance.GetResourcePath("M_VideoTextureMat_RectClip");
				if (!UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName().Contains("Vulkan"))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("GetRHIName()", UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName());
					buffer[1] = ("SupportVulkan()", UKuroRenderingRuntimeBPPluginBPLibrary.SupportVulkan());
					instance.Info((ELogModule)205, (ELogAuthor)48, "switch material to M_VideoTextureMat_RectClip", (ReadOnlySpan<(string, object)>)buffer);
					motorcycleTechTreeInfoPanel.HandleId = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(resourcePath, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
					{
						((UUIBatchGeometryRenderable)motorcycleTechTreeInfoPanel2.GetTexture(10)).SetCustomUIMaterial(material);
						loadPromise.TrySetResult();
					}), 102, "Ui.TrapDefenseUi");
					UniTask task = loadPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadMaterial_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_01a4;
				}
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("GetRHIName()", UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName());
				buffer2[1] = ("SupportVulkan()", UKuroRenderingRuntimeBPPluginBPLibrary.SupportVulkan());
				instance2.Info((ELogModule)205, (ELogAuthor)48, "[not] switch material to M_VideoTextureMat_RectClip_InvY", (ReadOnlySpan<(string, object)>)buffer2);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Invalid comparison between Unknown and I4
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeInfoPanel motorcycleTechTreeInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0173;
					}
					motorcycleTechTreeInfoPanel.SeqPlayer = new LevelSequencePlayer(motorcycleTechTreeInfoPanel.RootItem);
					motorcycleTechTreeInfoPanel.ConfirmBtnItem = new ButtonItem();
					motorcycleTechTreeInfoPanel.LockTipsItem = new FunctionalPanelConditionLock();
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						motorcycleTechTreeInfoPanel.ConfirmBtnItem.CreateThenShowByActorAsync(((UActorComponent)motorcycleTechTreeInfoPanel.GetButton(6)).GetOwner()),
						motorcycleTechTreeInfoPanel.LockTipsItem.CreateThenShowByActorAsync(((UActorComponent)motorcycleTechTreeInfoPanel.GetItem(12)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
				motorcycleTechTreeInfoPanel.ConfirmBtnItem.SetFunction(motorcycleTechTreeInfoPanel.OnConfirmBtnClick);
				motorcycleTechTreeInfoPanel.LockTipsItem.ButtonCallBack = motorcycleTechTreeInfoPanel.OnHelpBtnClick;
				if ((int)Info.Instance.PlatformType == 2)
				{
					val2 = motorcycleTechTreeInfoPanel.LoadMaterial();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0173;
				}
				goto IL_017a;
				IL_0173:
				val.GetResult();
				goto IL_017a;
				IL_017a:
				motorcycleTechTreeInfoPanel.MediaPlayer = new MediaPlayer(motorcycleTechTreeInfoPanel.GetTexture(10));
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
	private struct _003CRefreshAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeInfoPanel _003C_003E4__this;

		public MotorTechTreeNode treeNode;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0593: Unknown result type (might be due to invalid IL or missing references)
			//IL_0598: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			//IL_040c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_0433: Unknown result type (might be due to invalid IL or missing references)
			//IL_0438: Unknown result type (might be due to invalid IL or missing references)
			//IL_0454: Unknown result type (might be due to invalid IL or missing references)
			//IL_0459: Unknown result type (might be due to invalid IL or missing references)
			//IL_0473: Unknown result type (might be due to invalid IL or missing references)
			//IL_0478: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0507: Unknown result type (might be due to invalid IL or missing references)
			//IL_050c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0529: Unknown result type (might be due to invalid IL or missing references)
			//IL_052e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0538: Unknown result type (might be due to invalid IL or missing references)
			//IL_053d: Unknown result type (might be due to invalid IL or missing references)
			//IL_054e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0553: Unknown result type (might be due to invalid IL or missing references)
			//IL_0558: Unknown result type (might be due to invalid IL or missing references)
			//IL_055d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0561: Unknown result type (might be due to invalid IL or missing references)
			//IL_0566: Unknown result type (might be due to invalid IL or missing references)
			//IL_057b: Unknown result type (might be due to invalid IL or missing references)
			//IL_057d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeInfoPanel motorcycleTechTreeInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05af;
				}
				motorcycleTechTreeInfoPanel.Node = treeNode;
				Nullable motorTechTreeConfig = MotorConfig.Instance.GetMotorTechTreeConfig(treeNode.TreeType);
				Nullable motorTechConfig = MotorConfig.Instance.GetMotorTechConfig(treeNode.NodeId);
				if (motorTechTreeConfig.HasValue && motorTechConfig.HasValue)
				{
					MotorConfig instance = MotorConfig.Instance;
					MotorTech value = motorTechConfig.Value;
					Nullable motorTechTagConfig = instance.GetMotorTechTagConfig(value.TagId);
					if (motorTechTagConfig.HasValue)
					{
						EMotorTechTreeNodeStatus status = treeNode.Status;
						bool flag = status == EMotorTechTreeNodeStatus.Lock;
						bool flag2 = status == EMotorTechTreeNodeStatus.Activated;
						bool flag3 = status == EMotorTechTreeNodeStatus.CanUnlock;
						bool flag4 = MotorcycleDevelopModel.Instance.IsPreNodeActivated(treeNode);
						value = motorTechConfig.Value;
						motorcycleTechTreeInfoPanel.SetTextureByPath(value.Icon, motorcycleTechTreeInfoPanel.GetTexture(0));
						motorcycleTechTreeInfoPanel.GetItem(12).SetUIActive(flag || !flag4);
						UUIItem? item = motorcycleTechTreeInfoPanel.GetItem(11);
						value = motorTechConfig.Value;
						item.SetUIActive(value.Type == 0);
						motorcycleTechTreeInfoPanel.LockTipsItem.SetTextByTextId("MotorBike_TechTree_Locked_PreTech");
						if (flag)
						{
							value = motorTechConfig.Value;
							string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.UnlockConditionDesc, (string)null);
							string text = StringUtils.Format("({0}/{1})", new string[2]
							{
								treeNode.CurrentValue.ToString(),
								treeNode.TargetValue.ToString()
							});
							string textByText = localTextNew + text;
							motorcycleTechTreeInfoPanel.LockTipsItem.SetTextByText(textByText);
						}
						LguiUtil instance2 = LguiUtil.Instance;
						UUIText? text2 = motorcycleTechTreeInfoPanel.GetText(4);
						MotorTechTag value2 = motorTechTagConfig.Value;
						instance2.SetLocalTextNew(text2, value2.Name);
						UUIText? text3 = motorcycleTechTreeInfoPanel.GetText(4);
						value2 = motorTechTagConfig.Value;
						((UUIItem)text3).SetColor(FColor.FromHex(value2.NameColor));
						UUISprite? sprite = motorcycleTechTreeInfoPanel.GetSprite(2);
						value2 = motorTechTagConfig.Value;
						((UUIItem)sprite).SetColor(FColor.FromHex(value2.NameColor));
						UUISprite? sprite2 = motorcycleTechTreeInfoPanel.GetSprite(3);
						value2 = motorTechTagConfig.Value;
						((UUIItem)sprite2).SetColor(FColor.FromHex(value2.NameColor));
						((UUIItem)motorcycleTechTreeInfoPanel.GetSprite(3)).SetAlpha(0.3f);
						UUIItem? item2 = motorcycleTechTreeInfoPanel.GetItem(9);
						value = motorTechConfig.Value;
						item2.SetUIActive(!StringUtils.IsBlank(value.Video));
						string text4;
						if (PlayerInfoModel.Instance.GetPlayerGender() != EPlayerGender.Male)
						{
							value = motorTechConfig.Value;
							text4 = value.VideoFemale;
						}
						else
						{
							value = motorTechConfig.Value;
							text4 = value.Video;
						}
						string videoPath = text4;
						MediaPlayer? mediaPlayer = motorcycleTechTreeInfoPanel.MediaPlayer;
						value = motorTechConfig.Value;
						mediaPlayer.PlayVideo(value.VideoName, videoPath, isLooping: true);
						UUIText text5 = motorcycleTechTreeInfoPanel.GetText(7);
						int nodeLevel = treeNode.NodeLevel;
						value = motorTechConfig.Value;
						bool flag5 = nodeLevel >= value.GetTechLvArray().Length;
						motorcycleTechTreeInfoPanel.GetItem(13).SetUIActive(flag5);
						motorcycleTechTreeInfoPanel.ConfirmBtnItem.SetUiActive(visibility: false);
						if (flag3)
						{
							motorcycleTechTreeInfoPanel.ConfirmBtnItem.SetUiActive(flag4);
						}
						else if (flag2)
						{
							motorcycleTechTreeInfoPanel.ConfirmBtnItem.SetUiActive(!flag5);
						}
						if (flag3 | flag2)
						{
							bool flag6 = MotorcycleDevelopModel.Instance.CanUpgradeNode(treeNode);
							motorcycleTechTreeInfoPanel.ConfirmBtnItem.SetLocalTextNew(flag6 ? "MotorBike_TechTree_Activate" : "MotorBike_TechTree_GetTechCube");
							bool flag7 = !flag6;
							Nullable val2 = ((UUIItem)text5).changeColor;
							((UUIItem)text5).SetChangeColor(flag7, ref val2);
						}
						int nodeLevel2 = treeNode.NodeLevel;
						int num2 = ((nodeLevel2 == 0) ? (nodeLevel2 + 1) : nodeLevel2);
						int val3 = nodeLevel2 + 1;
						value = motorTechConfig.Value;
						int num3 = Math.Min(val3, value.GetTechLvArray().Length);
						MotorConfig instance3 = MotorConfig.Instance;
						value = motorTechConfig.Value;
						Nullable motorTechLvConfig = instance3.GetMotorTechLvConfig(value.GetTechLvArray()[num2 - 1]);
						MotorConfig instance4 = MotorConfig.Instance;
						value = motorTechConfig.Value;
						Nullable motorTechLvConfig2 = instance4.GetMotorTechLvConfig(value.GetTechLvArray()[num3 - 1]);
						string[] array = new string[2]
						{
							num2.ToString(),
							null
						};
						value = motorTechConfig.Value;
						array[1] = ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null) ?? "";
						string text6 = StringUtils.Format("Lv.{0} {1}", array);
						value = motorTechConfig.Value;
						string text7 = ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null) ?? "";
						value = motorTechConfig.Value;
						string notActivatedPreviewDesc = value.NotActivatedPreviewDesc;
						string[] array2 = new string[1];
						MotorTechLv value3 = motorTechLvConfig2.Value;
						array2[0] = value3.Consume.ToString();
						string text8 = StringUtils.Format("x{0}", array2);
						string text9 = ((nodeLevel2 == 0) ? text7 : text6);
						string text10;
						if (nodeLevel2 != 0)
						{
							value3 = motorTechLvConfig.Value;
							text10 = value3.Desc;
						}
						else
						{
							text10 = notActivatedPreviewDesc;
						}
						string textStringId = text10;
						motorcycleTechTreeInfoPanel.GetText(1).SetText(text9, true);
						text5.SetText(text8, true);
						LguiUtil.Instance.SetLocalTextNew(motorcycleTechTreeInfoPanel.GetText(5), textStringId);
						ItemConfig instance5 = ItemConfig.Instance;
						MotorTechTree value4 = motorTechTreeConfig.Value;
						ItemInfo value5 = instance5.GetConfig(value4.TpItemId).Value;
						string iconSmall = value5.IconSmall;
						UniTask[] array3 = new UniTask[2]
						{
							motorcycleTechTreeInfoPanel.SetTextureAsync(iconSmall, motorcycleTechTreeInfoPanel.GetTexture(8)),
							default
						};
						value2 = motorTechTagConfig.Value;
						array3[1] = motorcycleTechTreeInfoPanel.SetSpriteAsync(value2.Icon, motorcycleTechTreeInfoPanel.GetSprite(2), setSize: false);
						UniTask val4 = UniTask.WhenAll(array3);
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_05af;
					}
				}
				goto end_IL_000e;
				IL_05af:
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

	private const float TAG_BG_ALPHA = 0.3f;

	private MotorTechTreeNode? Node;

	private ButtonItem? ConfirmBtnItem;

	private FunctionalPanelConditionLock? LockTipsItem;

	private MediaPlayer? MediaPlayer;

	private int HandleId = -1;

	private LevelSequencePlayer? SeqPlayer;

	private bool IsLockByPlayerStatus => MotorcycleDevelopModel.Instance.IsSwitchTechTreePlayerLocked();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(3, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIText)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIItem)),
			(10, typeof(UUITexture)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (14, new Action<EToggleState>(OnTogEachLevelClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		MediaPlayer?.Clear();
		MediaPlayer = null;
		CancelLoad();
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__13))]
	public UniTask RefreshAsync(MotorTechTreeNode treeNode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.treeNode = treeNode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayChangeTween()
	{
		SeqPlayer.StopSequenceByKey("Change");
		SeqPlayer.PlayLevelSequenceByName("Change");
	}

	[AsyncStateMachine(typeof(_003CLoadMaterial_003Ed__15))]
	private UniTask LoadMaterial()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMaterial_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMaterial_003Ed__15>(ref obj);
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

	private void OnTogEachLevelClick(EToggleState toggleState)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (Node == null)
		{
			return;
		}
		Nullable motorTechConfig = MotorConfig.Instance.GetMotorTechConfig(Node.NodeId);
		if (!motorTechConfig.HasValue)
		{
			return;
		}
		List<IMotorTechLevelPoint> list = new List<IMotorTechLevelPoint>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			MotorTech value = motorTechConfig.Value;
			if (num2 >= value.GetTechLvArray().Length)
			{
				break;
			}
			MotorTechLevelPoint motorTechLevelPoint = new MotorTechLevelPoint
			{
				TargetLevel = num + 1,
				CurLevel = Node.NodeLevel
			};
			value = motorTechConfig.Value;
			motorTechLevelPoint.Title = value.Title;
			MotorTechLevelPoint motorTechLevelPoint2 = motorTechLevelPoint;
			MotorConfig instance = MotorConfig.Instance;
			value = motorTechConfig.Value;
			Nullable motorTechLvConfig = instance.GetMotorTechLvConfig(value.GetTechLvArray()[num]);
			MotorTechLv value2 = motorTechLvConfig.Value;
			motorTechLevelPoint2.Desc = value2.Desc;
			list.Add(motorTechLevelPoint2);
			num++;
		}
		UiManager.Instance.OpenView(EUiViewName.MotorcycleTechTreeLevelDetailView, list);
	}

	private void OnConfirmBtnClick(int _)
	{
		if (Node != null)
		{
			if (!MotorcycleDevelopModel.Instance.CanUpgradeNode(Node))
			{
				EventSystem.Instance.Emit(EEventName.SelectMotorDevelopTab, EUiTabViewName.MotorcycleTaskTabView);
			}
			else if (!IsLockByPlayerStatus)
			{
				MotorcycleDevelopController.Instance.RequestMotorTechLevelUp(Node.NodeId);
			}
		}
	}

	private void OnHelpBtnClick()
	{
		HelpController.Instance.OpenHelpById(470);
	}
}
