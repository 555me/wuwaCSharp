using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct TCsvTeleportTransitionData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ITeleportTransitionType_Union DataType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ITeleportTransitionType_Union.NONE;
			}
			return (ITeleportTransitionType_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static TCsvTeleportTransitionData GetRootAsTCsvTeleportTransitionData(ByteBuffer _bb)
	{
		return GetRootAsTCsvTeleportTransitionData(_bb, default);
	}

	public static TCsvTeleportTransitionData GetRootAsTCsvTeleportTransitionData(ByteBuffer _bb, TCsvTeleportTransitionData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvTeleportTransitionData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Data<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITeleportTransitionType DataAsITeleportTransitionType()
	{
		return this.Data<ITeleportTransitionType>().Value;
	}

	public ITeleportTransitionWithMp4 DataAsITeleportTransitionWithMp4()
	{
		return this.Data<ITeleportTransitionWithMp4>().Value;
	}

	public ITeleportTransitionWithEffect DataAsITeleportTransitionWithEffect()
	{
		return this.Data<ITeleportTransitionWithEffect>().Value;
	}

	public ITeleportTransitionWithCenterText DataAsITeleportTransitionWithCenterText()
	{
		return this.Data<ITeleportTransitionWithCenterText>().Value;
	}

	public ITeleportTransitionWithFadeInScreen DataAsITeleportTransitionWithFadeInScreen()
	{
		return this.Data<ITeleportTransitionWithFadeInScreen>().Value;
	}

	public ITeleportTransitionInDigitalScreen DataAsITeleportTransitionInDigitalScreen()
	{
		return this.Data<ITeleportTransitionInDigitalScreen>().Value;
	}

	public ITeleportTransitionWithCustomLoading DataAsITeleportTransitionWithCustomLoading()
	{
		return this.Data<ITeleportTransitionWithCustomLoading>().Value;
	}

	public ITeleportTransitionWithSpecialCustomLoading DataAsITeleportTransitionWithSpecialCustomLoading()
	{
		return this.Data<ITeleportTransitionWithSpecialCustomLoading>().Value;
	}

	public ITeleportTransitionWithPlayFlow DataAsITeleportTransitionWithPlayFlow()
	{
		return this.Data<ITeleportTransitionWithPlayFlow>().Value;
	}

	public ITeleportTransitionWithCustomScreen DataAsITeleportTransitionWithCustomScreen()
	{
		return this.Data<ITeleportTransitionWithCustomScreen>().Value;
	}

	public ITeleportTransitionInSeamlessType DataAsITeleportTransitionInSeamlessType()
	{
		return this.Data<ITeleportTransitionInSeamlessType>().Value;
	}

	public ITeleportTransitionWithCharacterDisplay DataAsITeleportTransitionWithCharacterDisplay()
	{
		return this.Data<ITeleportTransitionWithCharacterDisplay>().Value;
	}
}
