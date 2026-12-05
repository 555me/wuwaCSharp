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

public class MotorcycleMusicDetailView : UiViewBase
{
	private class EComponents
	{
		public const int BtnMask = 0;

		public const int TexAlbum = 1;

		public const int TxtAlbumName = 2;

		public const int TxtMusicName = 3;

		public const int TxtDesc = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleMusicDetailView _003C_003E4__this;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			MotorcycleMusicDetailView motorcycleMusicDetailView = _003C_003E4__this;
			try
			{
				int id = (motorcycleMusicDetailView.OpenParam as int?) ?? (-1);
				Nullable val = PhonographConfig.Instance?.GetMusicById(id);
				if (val.HasValue)
				{
					UUIText? text = motorcycleMusicDetailView.GetText(4);
					PhonographMusic value = val.Value;
					text.ShowTextNew(value.UnlockConditionText);
					UUIText? text2 = motorcycleMusicDetailView.GetText(3);
					value = val.Value;
					text2.ShowTextNew(value.Title);
					value = val.Value;
					if (value.GetAlbumArray().Length != 0)
					{
						PhonographConfig instance = PhonographConfig.Instance;
						Nullable val2;
						if (instance == null)
						{
							val2 = null;
						}
						else
						{
							value = val.Value;
							val2 = instance.GetMusicAlbumById(value.GetAlbumArray()[0]);
						}
						Nullable val3 = val2;
						if (val3.HasValue)
						{
							UUIText? text3 = motorcycleMusicDetailView.GetText(2);
							PhonographAlbum value2 = val3.Value;
							text3.ShowTextNew(value2.Title);
							value2 = val3.Value;
							motorcycleMusicDetailView.SetTextureByPath(value2.Cover, motorcycleMusicDetailView.GetTexture(1));
						}
					}
				}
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

	public MotorcycleMusicDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickMaskBtn)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickMaskBtn()
	{
		CloseMe();
	}
}
