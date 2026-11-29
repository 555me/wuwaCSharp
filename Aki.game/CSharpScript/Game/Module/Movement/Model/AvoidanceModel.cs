using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Movement.Model;

[Model(0)]
public class AvoidanceModel : ModelBase
{
	private bool[][]? SingleBitMask;

	private bool[]? ZeroTuple32Internal;

	private readonly bool ReuseZeroTuple = true;

	public readonly bool UseRVOAvoidance;

	public readonly float SceneItemAvoidanceRadius = 200f;

	private static AvoidanceModel? _Instance;

	public bool[] ZeroTuple32
	{
		get
		{
			if (ZeroTuple32Internal == null)
			{
				ZeroTuple32Internal = new bool[32];
				for (int i = 0; i < 32; i++)
				{
					ZeroTuple32Internal[i] = false;
				}
			}
			return ZeroTuple32Internal;
		}
	}

	public FNavAvoidanceMask PlayerAvoidanceGroupMask => GetSingleBitMask(31);

	public FNavAvoidanceMask SceneItemAvoidanceGroupMask => GetSingleBitMask(6);

	public FNavAvoidanceMask SceneItemGroupsToAvoidMask => GetSingleBitMask(31);

	public static AvoidanceModel Instance => _Instance;

	public FNavAvoidanceMask GetSingleBitMask(int bitIndex)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected Obj, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Expected Obj, but got Unknown
		if (bitIndex < 0 || bitIndex >= 32)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)73, $"[AvoidanceModel.GetSingleBitMask] {bitIndex}非法", default(ReadOnlySpan<(string, object)>));
			return new FNavAvoidanceMask();
		}
		if (ReuseZeroTuple)
		{
			ZeroTuple32[bitIndex] = true;
			FNavAvoidanceMask val = new FNavAvoidanceMask
			{
				bGroup0 = ZeroTuple32[0],
				bGroup1 = ZeroTuple32[1],
				bGroup2 = ZeroTuple32[2],
				bGroup3 = ZeroTuple32[3],
				bGroup4 = ZeroTuple32[4],
				bGroup5 = ZeroTuple32[5],
				bGroup6 = ZeroTuple32[6],
				bGroup7 = ZeroTuple32[7],
				bGroup8 = ZeroTuple32[8],
				bGroup9 = ZeroTuple32[9],
				bGroup10 = ZeroTuple32[10],
				bGroup11 = ZeroTuple32[11],
				bGroup12 = ZeroTuple32[12],
				bGroup13 = ZeroTuple32[13],
				bGroup14 = ZeroTuple32[14],
				bGroup15 = ZeroTuple32[15],
				bGroup16 = ZeroTuple32[16],
				bGroup17 = ZeroTuple32[17],
				bGroup18 = ZeroTuple32[18],
				bGroup19 = ZeroTuple32[19],
				bGroup20 = ZeroTuple32[20],
				bGroup21 = ZeroTuple32[21],
				bGroup22 = ZeroTuple32[22],
				bGroup23 = ZeroTuple32[23],
				bGroup24 = ZeroTuple32[24],
				bGroup25 = ZeroTuple32[25],
				bGroup26 = ZeroTuple32[26],
				bGroup27 = ZeroTuple32[27],
				bGroup28 = ZeroTuple32[28],
				bGroup29 = ZeroTuple32[29],
				bGroup30 = ZeroTuple32[30],
				bGroup31 = ZeroTuple32[31]
			};
			ZeroTuple32[bitIndex] = false;
			return val;
		}
		if (SingleBitMask == null)
		{
			SingleBitMask = new bool[32][];
		}
		if (SingleBitMask[bitIndex].Length == 0)
		{
			SingleBitMask[bitIndex] = new bool[32];
			for (int i = 0; i < 32; i++)
			{
				SingleBitMask[bitIndex][i] = false;
			}
			SingleBitMask[bitIndex][bitIndex] = true;
		}
		return new FNavAvoidanceMask
		{
			bGroup0 = SingleBitMask[bitIndex][0],
			bGroup1 = SingleBitMask[bitIndex][1],
			bGroup2 = SingleBitMask[bitIndex][2],
			bGroup3 = SingleBitMask[bitIndex][3],
			bGroup4 = SingleBitMask[bitIndex][4],
			bGroup5 = SingleBitMask[bitIndex][5],
			bGroup6 = SingleBitMask[bitIndex][6],
			bGroup7 = SingleBitMask[bitIndex][7],
			bGroup8 = SingleBitMask[bitIndex][8],
			bGroup9 = SingleBitMask[bitIndex][9],
			bGroup10 = SingleBitMask[bitIndex][10],
			bGroup11 = SingleBitMask[bitIndex][11],
			bGroup12 = SingleBitMask[bitIndex][12],
			bGroup13 = SingleBitMask[bitIndex][13],
			bGroup14 = SingleBitMask[bitIndex][14],
			bGroup15 = SingleBitMask[bitIndex][15],
			bGroup16 = SingleBitMask[bitIndex][16],
			bGroup17 = SingleBitMask[bitIndex][17],
			bGroup18 = SingleBitMask[bitIndex][18],
			bGroup19 = SingleBitMask[bitIndex][19],
			bGroup20 = SingleBitMask[bitIndex][20],
			bGroup21 = SingleBitMask[bitIndex][21],
			bGroup22 = SingleBitMask[bitIndex][22],
			bGroup23 = SingleBitMask[bitIndex][23],
			bGroup24 = SingleBitMask[bitIndex][24],
			bGroup25 = SingleBitMask[bitIndex][25],
			bGroup26 = SingleBitMask[bitIndex][26],
			bGroup27 = SingleBitMask[bitIndex][27],
			bGroup28 = SingleBitMask[bitIndex][28],
			bGroup29 = SingleBitMask[bitIndex][29],
			bGroup30 = SingleBitMask[bitIndex][30],
			bGroup31 = SingleBitMask[bitIndex][31]
		};
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public static AvoidanceModel GetOrCreateInstance()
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
		_Instance = new AvoidanceModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AvoidanceModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
