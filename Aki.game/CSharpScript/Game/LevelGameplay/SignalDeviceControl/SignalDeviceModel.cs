using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

namespace CSharpScript.Game.LevelGamePlay.SignalDeviceControl;

public class SignalDeviceModel : ModelBase
{
	public int GridNum = 25;

	private List<IGridState> GridStateArray = new List<IGridState>();

	private List<int> LinkingArray = new List<int>();

	public EPieceColorType CurrentColor;

	public Rotator CacheRotator = Rotator.Create(0f, 0f, 0f);

	public EViewType ViewType;

	public readonly Dictionary<ENeighborType, int> RotateMap = new Dictionary<ENeighborType, int>
	{
		{
			ENeighborType.None,
			0
		},
		{
			ENeighborType.ToDown,
			-90
		},
		{
			ENeighborType.ToUp,
			90
		},
		{
			ENeighborType.ToLeft,
			180
		},
		{
			ENeighborType.ToRight,
			0
		}
	};

	private static SignalDeviceModel? _Instance;

	public static int ROWNUM => 5;

	public static SignalDeviceModel Instance => _Instance;

	public void InitData(List<IColorPiece> config)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		GridStateArray = new List<IGridState>(GridNum);
		for (int i = 0; i < GridNum; i++)
		{
			GridStateArray.Add(new GridState
			{
				IsFinished = false,
				Color = config[i].Color
			});
		}
		ResetLinking();
	}

	public void ResetData()
	{
		foreach (IGridState item in GridStateArray)
		{
			item.IsFinished = false;
		}
		ResetLinking();
		EventSystem.Instance.Emit(EEventName.OnSignalDeviceReset);
	}

	public bool IsGridFinished(int index)
	{
		if (index >= 0 && index < GridStateArray.Count)
		{
			return GridStateArray[index].IsFinished;
		}
		return false;
	}

	public EPieceColorType GetGridColor(int index)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (index < 0 || index >= GridStateArray.Count)
		{
			return (EPieceColorType)0;
		}
		return GridStateArray[index].Color;
	}

	public void LinkingStart(int index, EPieceColorType color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CurrentColor = color;
		LinkingArray = new List<int> { index };
	}

	public void Linking(int index)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		int num = LinkingArray[LinkingArray.Count - 1];
		if (!LinkingArray.Contains(index) && NeighboringType(num, index) != ENeighborType.None && LinkingValid(index))
		{
			LinkingArray.Add(index);
			EventSystem.Instance.Emit(EEventName.OnSignalDeviceLinking, p1: true, num, GridStateArray[num].Color == CurrentColor, index, GridStateArray[index].Color == CurrentColor);
			if (GridStateArray[index].Color == CurrentColor)
			{
				CheckLinking(index);
			}
		}
		else if (LinkingArray.Count > 1 && LinkingArray.IndexOf(index) == LinkingArray.Count - 2)
		{
			LinkingArray.RemoveAt(LinkingArray.Count - 1);
			EventSystem.Instance.Emit(EEventName.OnSignalDeviceLinking, p1: false, num, GridStateArray[num].Color == CurrentColor, index, GridStateArray[index].Color == CurrentColor);
		}
	}

	public ENeighborType NeighboringType(int indexFrom, int indexTo)
	{
		int num = indexFrom - indexTo;
		if ((num == -1 && indexTo % 5 == 0) || (num == 1 && indexFrom % 5 == 0))
		{
			return ENeighborType.None;
		}
		return num switch
		{
			1 => ENeighborType.ToLeft, 
			-1 => ENeighborType.ToRight, 
			5 => ENeighborType.ToUp, 
			-5 => ENeighborType.ToDown, 
			_ => ENeighborType.None, 
		};
	}

	private bool LinkingValid(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GridStateArray[index].Color != 0 || GridStateArray[index].IsFinished)
		{
			return GridStateArray[index].Color == CurrentColor;
		}
		return true;
	}

	public void CheckLinking(int index)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (LinkingArray.Count != 0)
		{
			int index2 = LinkingArray[LinkingArray.Count - 1];
			if (GetGridColor(index2) != CurrentColor || LinkingArray.Count == 1)
			{
				CancelCurrentLinking();
			}
			else
			{
				MarkCurrentLinking();
			}
		}
	}

	public void MarkCurrentLinking()
	{
		EventSystem.Instance.Emit(EEventName.OnSignalDeviceLinkingCheck, true, (IReadOnlyList<int>)LinkingArray);
		foreach (int item in LinkingArray)
		{
			GridStateArray[item].IsFinished = true;
		}
		ResetLinking();
		if (CheckFinished())
		{
			RequestFinish();
		}
	}

	public void CancelCurrentLinking()
	{
		EventSystem.Instance.Emit(EEventName.OnSignalDeviceLinkingCheck, false, (IReadOnlyList<int>)LinkingArray);
		ResetLinking();
	}

	private bool CheckFinished()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		foreach (IGridState item in GridStateArray)
		{
			if ((int)item.Color != 0 && !item.IsFinished)
			{
				return false;
			}
		}
		return true;
	}

	private void RequestFinish()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		EventSystem.Instance.Emit(EEventName.OnSignalDeviceFinish);
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			UiGamePlayRequest val = UiGamePlayRequest.Create();
			val.GamePlayKey = "0";
			val.Type = (UiGamePlayType)4;
			Net.Instance.Call((ERequestMessageId)24744, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? val2) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				if ((int)((UiGamePlayResponse)msg).ErrorId == 0)
				{
					ClearData();
					SignalDeviceController.Instance.CallFinishCallback();
				}
			}), 0);
		}), (float)(int)(1.7 * (double)TimeUtil.Instance.InverseMillisecond), (Stat)null, (string)null, true, 1f);
	}

	private void ClearData()
	{
		GridStateArray.Clear();
		ResetLinking();
	}

	private void ResetLinking()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		LinkingArray.Clear();
		CurrentColor = (EPieceColorType)0;
	}

	public static SignalDeviceModel GetOrCreateInstance()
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
		_Instance = new SignalDeviceModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SignalDeviceModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
