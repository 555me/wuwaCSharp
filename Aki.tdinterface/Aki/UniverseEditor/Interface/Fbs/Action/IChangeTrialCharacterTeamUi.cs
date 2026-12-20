using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeTrialCharacterTeamUi : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TTrialCharacterTeamUiOperation OperationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TTrialCharacterTeamUiOperation.NONE;
			}
			return (TTrialCharacterTeamUiOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IChangeTrialCharacterTeamUi GetRootAsIChangeTrialCharacterTeamUi(ByteBuffer _bb)
	{
		return GetRootAsIChangeTrialCharacterTeamUi(_bb, default);
	}

	public static IChangeTrialCharacterTeamUi GetRootAsIChangeTrialCharacterTeamUi(ByteBuffer _bb, IChangeTrialCharacterTeamUi obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeTrialCharacterTeamUi __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Operation<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRestoreTrialCharacterTeamUi OperationAsIRestoreTrialCharacterTeamUi()
	{
		return this.Operation<IRestoreTrialCharacterTeamUi>().Value;
	}

	public ISwitchTrialCharacterTeamUi OperationAsISwitchTrialCharacterTeamUi()
	{
		return this.Operation<ISwitchTrialCharacterTeamUi>().Value;
	}
}
