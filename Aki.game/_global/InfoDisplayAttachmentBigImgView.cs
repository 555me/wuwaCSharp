using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InfoDisplayAttachmentBigImgView : UiViewBase
{
	private enum EInfoDisplayImgViewComponents
	{
		TexInfoImage,
		CloseMaskBtn,
		SpineItem,
		SpineFatherNode,
		TexBgFrame
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfoDisplayAttachmentBigImgView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfoDisplayAttachmentBigImgView infoDisplayAttachmentBigImgView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				}
				infoDisplayAttachmentBigImgView.CurrentShowAttachmentType = InfoDisplayModel.Instance.GetCurrentShowAttachmentType();
				((UUIItem)infoDisplayAttachmentBigImgView.GetTexture(0)).SetUIActive(false);
				infoDisplayAttachmentBigImgView.GetItem(3).SetUIActive(false);
				((UUIItem)infoDisplayAttachmentBigImgView.GetTexture(4)).SetUIActive(false);
				if (infoDisplayAttachmentBigImgView.CurrentShowAttachmentType == EAttachmentType.Image)
				{
					((UUIItem)infoDisplayAttachmentBigImgView.GetTexture(0)).SetUIActive(true);
					((UUIItem)infoDisplayAttachmentBigImgView.GetTexture(4)).SetUIActive(true);
					string path = InfoDisplayModel.Instance.CurrentCurrentInformationTexture();
					UUITexture texture = infoDisplayAttachmentBigImgView.GetTexture(0);
					infoDisplayAttachmentBigImgView.SetTextureByPath(path, texture);
				}
				else if (infoDisplayAttachmentBigImgView.CurrentShowAttachmentType == EAttachmentType.Spine)
				{
					infoDisplayAttachmentBigImgView.GetItem(3).SetUIActive(true);
					string currentShowSpineAtlasPath = InfoDisplayModel.Instance.GetCurrentShowSpineAtlasPath();
					string currentShowSpineDataPath = InfoDisplayModel.Instance.GetCurrentShowSpineDataPath();
					UniTask val2 = infoDisplayAttachmentBigImgView.SetSpineAssetByPath(currentShowSpineAtlasPath, currentShowSpineDataPath, infoDisplayAttachmentBigImgView.GetSpine(2));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_012f;
				}
				goto end_IL_000e;
				IL_012f:
				val.GetResult();
				string animName = InfoDisplayModel.Instance.GetAnimName();
				USpineSkeletonAnimationComponent spine = infoDisplayAttachmentBigImgView.GetSpine(2);
				if (spine != null)
				{
					TArray<string> val3 = new TArray<string>();
					((USpineSkeletonComponent)spine).GetAnimations(ref val3);
					if (val3 != null && val3.Num() > 0)
					{
						if (val3.Contains(animName))
						{
							spine.SetAnimation(0, animName, true);
						}
						else
						{
							Log.Instance.Error((ELogModule)316, (ELogAuthor)44, "[Spine异常]Spine骨骼资源中不支持该动画名： " + animName + ", 请检查资源是否为通用资源（通用资源强制使用\"idle\"）,请检查男女查分是否正确", default(ReadOnlySpan<(string, object)>));
						}
					}
					else
					{
						Log.Instance.Error((ELogModule)316, (ELogAuthor)44, "[Spine异常]Spine骨骼资源中动画名列表无法获取，或为空列表，请检查！", default(ReadOnlySpan<(string, object)>));
					}
				}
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

	private EAttachmentType CurrentShowAttachmentType;

	public InfoDisplayAttachmentBigImgView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickCloseBtn));
		BtnBindInfo = list2;
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
