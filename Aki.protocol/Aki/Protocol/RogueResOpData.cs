using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueResOpData : IMessage<RogueResOpData>, IMessage, IEquatable<RogueResOpData>, IDeepCloneable<RogueResOpData>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		MoveOp = 1,
		GridEventOp = 2,
		SelectViewOp = 3,
		ShowViewOp = 4,
		RogueGotoLevelPlayOp = 5,
		RollBuffBondLinkIdOp = 6,
		FallbackView = 9,
		LightBlockByLocationOp = 10,
		MapTeleportByLocationOp = 11,
		ChangeEventByPosOp = 12
	}

	private static readonly MessageParser<RogueResOpData> _parser = new MessageParser<RogueResOpData>((Func<RogueResOpData>)(() => new RogueResOpData()));

	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 1000;

	private int incId_;

	public const int RogueResOpTypeFieldNumber = 1001;

	private RogueResOpType rogueResOpType_;

	public const int MoveOpFieldNumber = 1;

	public const int GridEventOpFieldNumber = 2;

	public const int SelectViewOpFieldNumber = 3;

	public const int ShowViewOpFieldNumber = 4;

	public const int RogueGotoLevelPlayOpFieldNumber = 5;

	public const int RollBuffBondLinkIdOpFieldNumber = 6;

	public const int FallbackViewFieldNumber = 9;

	public const int LightBlockByLocationOpFieldNumber = 10;

	public const int MapTeleportByLocationOpFieldNumber = 11;

	public const int ChangeEventByPosOpFieldNumber = 12;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueResOpData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResOpType RogueResOpType
	{
		get
		{
			return rogueResOpType_;
		}
		set
		{
			rogueResOpType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveOp MoveOp
	{
		get
		{
			if (dataCase_ != DataOneofCase.MoveOp)
			{
				return null;
			}
			return (MoveOp)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MoveOp : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridEventOp GridEventOp
	{
		get
		{
			if (dataCase_ != DataOneofCase.GridEventOp)
			{
				return null;
			}
			return (GridEventOp)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.GridEventOp : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SelectViewOp SelectViewOp
	{
		get
		{
			if (dataCase_ != DataOneofCase.SelectViewOp)
			{
				return null;
			}
			return (SelectViewOp)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SelectViewOp : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShowViewOp ShowViewOp
	{
		get
		{
			if (dataCase_ != DataOneofCase.ShowViewOp)
			{
				return null;
			}
			return (ShowViewOp)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ShowViewOp : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueGotoLevelPlayOp RogueGotoLevelPlayOp
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueGotoLevelPlayOp)
			{
				return null;
			}
			return (RogueGotoLevelPlayOp)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueGotoLevelPlayOp : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBuffBondLinkIdOp RollBuffBondLinkIdOp
	{
		get
		{
			if (dataCase_ != DataOneofCase.RollBuffBondLinkIdOp)
			{
				return null;
			}
			return (RollBuffBondLinkIdOp)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RollBuffBondLinkIdOp : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FallbackViewOp FallbackView
	{
		get
		{
			if (dataCase_ != DataOneofCase.FallbackView)
			{
				return null;
			}
			return (FallbackViewOp)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.FallbackView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LightBlockByLocationOp LightBlockByLocationOp
	{
		get
		{
			if (dataCase_ != DataOneofCase.LightBlockByLocationOp)
			{
				return null;
			}
			return (LightBlockByLocationOp)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.LightBlockByLocationOp : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapTeleportByLocationOp MapTeleportByLocationOp
	{
		get
		{
			if (dataCase_ != DataOneofCase.MapTeleportByLocationOp)
			{
				return null;
			}
			return (MapTeleportByLocationOp)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MapTeleportByLocationOp : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeEventByPosOp ChangeEventByPosOp
	{
		get
		{
			if (dataCase_ != DataOneofCase.ChangeEventByPosOp)
			{
				return null;
			}
			return (ChangeEventByPosOp)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ChangeEventByPosOp : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static RogueResOpData Create()
	{
		return new RogueResOpData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResOpData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResOpData(RogueResOpData other)
		: this()
	{
		incId_ = other.incId_;
		rogueResOpType_ = other.rogueResOpType_;
		switch (other.DataCase)
		{
		case DataOneofCase.MoveOp:
			MoveOp = other.MoveOp.Clone();
			break;
		case DataOneofCase.GridEventOp:
			GridEventOp = other.GridEventOp.Clone();
			break;
		case DataOneofCase.SelectViewOp:
			SelectViewOp = other.SelectViewOp.Clone();
			break;
		case DataOneofCase.ShowViewOp:
			ShowViewOp = other.ShowViewOp.Clone();
			break;
		case DataOneofCase.RogueGotoLevelPlayOp:
			RogueGotoLevelPlayOp = other.RogueGotoLevelPlayOp.Clone();
			break;
		case DataOneofCase.RollBuffBondLinkIdOp:
			RollBuffBondLinkIdOp = other.RollBuffBondLinkIdOp.Clone();
			break;
		case DataOneofCase.FallbackView:
			FallbackView = other.FallbackView.Clone();
			break;
		case DataOneofCase.LightBlockByLocationOp:
			LightBlockByLocationOp = other.LightBlockByLocationOp.Clone();
			break;
		case DataOneofCase.MapTeleportByLocationOp:
			MapTeleportByLocationOp = other.MapTeleportByLocationOp.Clone();
			break;
		case DataOneofCase.ChangeEventByPosOp:
			ChangeEventByPosOp = other.ChangeEventByPosOp.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResOpData Clone()
	{
		return new RogueResOpData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResOpData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResOpData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (RogueResOpType != other.RogueResOpType)
		{
			return false;
		}
		if (!object.Equals(MoveOp, other.MoveOp))
		{
			return false;
		}
		if (!object.Equals(GridEventOp, other.GridEventOp))
		{
			return false;
		}
		if (!object.Equals(SelectViewOp, other.SelectViewOp))
		{
			return false;
		}
		if (!object.Equals(ShowViewOp, other.ShowViewOp))
		{
			return false;
		}
		if (!object.Equals(RogueGotoLevelPlayOp, other.RogueGotoLevelPlayOp))
		{
			return false;
		}
		if (!object.Equals(RollBuffBondLinkIdOp, other.RollBuffBondLinkIdOp))
		{
			return false;
		}
		if (!object.Equals(FallbackView, other.FallbackView))
		{
			return false;
		}
		if (!object.Equals(LightBlockByLocationOp, other.LightBlockByLocationOp))
		{
			return false;
		}
		if (!object.Equals(MapTeleportByLocationOp, other.MapTeleportByLocationOp))
		{
			return false;
		}
		if (!object.Equals(ChangeEventByPosOp, other.ChangeEventByPosOp))
		{
			return false;
		}
		if (DataCase != other.DataCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (RogueResOpType != RogueResOpType.Unkonw)
		{
			num ^= RogueResOpType.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MoveOp)
		{
			num ^= MoveOp.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.GridEventOp)
		{
			num ^= GridEventOp.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SelectViewOp)
		{
			num ^= SelectViewOp.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ShowViewOp)
		{
			num ^= ShowViewOp.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueGotoLevelPlayOp)
		{
			num ^= RogueGotoLevelPlayOp.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RollBuffBondLinkIdOp)
		{
			num ^= RollBuffBondLinkIdOp.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.FallbackView)
		{
			num ^= FallbackView.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.LightBlockByLocationOp)
		{
			num ^= LightBlockByLocationOp.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MapTeleportByLocationOp)
		{
			num ^= MapTeleportByLocationOp.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ChangeEventByPosOp)
		{
			num ^= ChangeEventByPosOp.GetHashCode();
		}
		num ^= (int)dataCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (dataCase_ == DataOneofCase.MoveOp)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)MoveOp);
		}
		if (dataCase_ == DataOneofCase.GridEventOp)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)GridEventOp);
		}
		if (dataCase_ == DataOneofCase.SelectViewOp)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)SelectViewOp);
		}
		if (dataCase_ == DataOneofCase.ShowViewOp)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)ShowViewOp);
		}
		if (dataCase_ == DataOneofCase.RogueGotoLevelPlayOp)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)RogueGotoLevelPlayOp);
		}
		if (dataCase_ == DataOneofCase.RollBuffBondLinkIdOp)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)RollBuffBondLinkIdOp);
		}
		if (dataCase_ == DataOneofCase.FallbackView)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)FallbackView);
		}
		if (dataCase_ == DataOneofCase.LightBlockByLocationOp)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)LightBlockByLocationOp);
		}
		if (dataCase_ == DataOneofCase.MapTeleportByLocationOp)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)MapTeleportByLocationOp);
		}
		if (dataCase_ == DataOneofCase.ChangeEventByPosOp)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)ChangeEventByPosOp);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)192, (byte)62);
			output.WriteInt32(IncId);
		}
		if (RogueResOpType != RogueResOpType.Unkonw)
		{
			output.WriteRawTag((byte)200, (byte)62);
			output.WriteEnum((int)RogueResOpType);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IncId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (RogueResOpType != RogueResOpType.Unkonw)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)RogueResOpType);
		}
		if (dataCase_ == DataOneofCase.MoveOp)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MoveOp);
		}
		if (dataCase_ == DataOneofCase.GridEventOp)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GridEventOp);
		}
		if (dataCase_ == DataOneofCase.SelectViewOp)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SelectViewOp);
		}
		if (dataCase_ == DataOneofCase.ShowViewOp)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ShowViewOp);
		}
		if (dataCase_ == DataOneofCase.RogueGotoLevelPlayOp)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueGotoLevelPlayOp);
		}
		if (dataCase_ == DataOneofCase.RollBuffBondLinkIdOp)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RollBuffBondLinkIdOp);
		}
		if (dataCase_ == DataOneofCase.FallbackView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FallbackView);
		}
		if (dataCase_ == DataOneofCase.LightBlockByLocationOp)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LightBlockByLocationOp);
		}
		if (dataCase_ == DataOneofCase.MapTeleportByLocationOp)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MapTeleportByLocationOp);
		}
		if (dataCase_ == DataOneofCase.ChangeEventByPosOp)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeEventByPosOp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResOpData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IncId != 0)
		{
			IncId = other.IncId;
		}
		if (other.RogueResOpType != RogueResOpType.Unkonw)
		{
			RogueResOpType = other.RogueResOpType;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.MoveOp:
			if (MoveOp == null)
			{
				MoveOp = new MoveOp();
			}
			MoveOp.MergeFrom(other.MoveOp);
			break;
		case DataOneofCase.GridEventOp:
			if (GridEventOp == null)
			{
				GridEventOp = new GridEventOp();
			}
			GridEventOp.MergeFrom(other.GridEventOp);
			break;
		case DataOneofCase.SelectViewOp:
			if (SelectViewOp == null)
			{
				SelectViewOp = new SelectViewOp();
			}
			SelectViewOp.MergeFrom(other.SelectViewOp);
			break;
		case DataOneofCase.ShowViewOp:
			if (ShowViewOp == null)
			{
				ShowViewOp = new ShowViewOp();
			}
			ShowViewOp.MergeFrom(other.ShowViewOp);
			break;
		case DataOneofCase.RogueGotoLevelPlayOp:
			if (RogueGotoLevelPlayOp == null)
			{
				RogueGotoLevelPlayOp = new RogueGotoLevelPlayOp();
			}
			RogueGotoLevelPlayOp.MergeFrom(other.RogueGotoLevelPlayOp);
			break;
		case DataOneofCase.RollBuffBondLinkIdOp:
			if (RollBuffBondLinkIdOp == null)
			{
				RollBuffBondLinkIdOp = new RollBuffBondLinkIdOp();
			}
			RollBuffBondLinkIdOp.MergeFrom(other.RollBuffBondLinkIdOp);
			break;
		case DataOneofCase.FallbackView:
			if (FallbackView == null)
			{
				FallbackView = new FallbackViewOp();
			}
			FallbackView.MergeFrom(other.FallbackView);
			break;
		case DataOneofCase.LightBlockByLocationOp:
			if (LightBlockByLocationOp == null)
			{
				LightBlockByLocationOp = new LightBlockByLocationOp();
			}
			LightBlockByLocationOp.MergeFrom(other.LightBlockByLocationOp);
			break;
		case DataOneofCase.MapTeleportByLocationOp:
			if (MapTeleportByLocationOp == null)
			{
				MapTeleportByLocationOp = new MapTeleportByLocationOp();
			}
			MapTeleportByLocationOp.MergeFrom(other.MapTeleportByLocationOp);
			break;
		case DataOneofCase.ChangeEventByPosOp:
			if (ChangeEventByPosOp == null)
			{
				ChangeEventByPosOp = new ChangeEventByPosOp();
			}
			ChangeEventByPosOp.MergeFrom(other.ChangeEventByPosOp);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
			{
				MoveOp moveOp = new MoveOp();
				if (dataCase_ == DataOneofCase.MoveOp)
				{
					moveOp.MergeFrom(MoveOp);
				}
				input.ReadMessage((IMessage)(object)moveOp);
				MoveOp = moveOp;
				break;
			}
			case 18u:
			{
				GridEventOp gridEventOp = new GridEventOp();
				if (dataCase_ == DataOneofCase.GridEventOp)
				{
					gridEventOp.MergeFrom(GridEventOp);
				}
				input.ReadMessage((IMessage)(object)gridEventOp);
				GridEventOp = gridEventOp;
				break;
			}
			case 26u:
			{
				SelectViewOp selectViewOp = new SelectViewOp();
				if (dataCase_ == DataOneofCase.SelectViewOp)
				{
					selectViewOp.MergeFrom(SelectViewOp);
				}
				input.ReadMessage((IMessage)(object)selectViewOp);
				SelectViewOp = selectViewOp;
				break;
			}
			case 34u:
			{
				ShowViewOp showViewOp = new ShowViewOp();
				if (dataCase_ == DataOneofCase.ShowViewOp)
				{
					showViewOp.MergeFrom(ShowViewOp);
				}
				input.ReadMessage((IMessage)(object)showViewOp);
				ShowViewOp = showViewOp;
				break;
			}
			case 42u:
			{
				RogueGotoLevelPlayOp rogueGotoLevelPlayOp = new RogueGotoLevelPlayOp();
				if (dataCase_ == DataOneofCase.RogueGotoLevelPlayOp)
				{
					rogueGotoLevelPlayOp.MergeFrom(RogueGotoLevelPlayOp);
				}
				input.ReadMessage((IMessage)(object)rogueGotoLevelPlayOp);
				RogueGotoLevelPlayOp = rogueGotoLevelPlayOp;
				break;
			}
			case 50u:
			{
				RollBuffBondLinkIdOp rollBuffBondLinkIdOp = new RollBuffBondLinkIdOp();
				if (dataCase_ == DataOneofCase.RollBuffBondLinkIdOp)
				{
					rollBuffBondLinkIdOp.MergeFrom(RollBuffBondLinkIdOp);
				}
				input.ReadMessage((IMessage)(object)rollBuffBondLinkIdOp);
				RollBuffBondLinkIdOp = rollBuffBondLinkIdOp;
				break;
			}
			case 74u:
			{
				FallbackViewOp fallbackViewOp = new FallbackViewOp();
				if (dataCase_ == DataOneofCase.FallbackView)
				{
					fallbackViewOp.MergeFrom(FallbackView);
				}
				input.ReadMessage((IMessage)(object)fallbackViewOp);
				FallbackView = fallbackViewOp;
				break;
			}
			case 82u:
			{
				LightBlockByLocationOp lightBlockByLocationOp = new LightBlockByLocationOp();
				if (dataCase_ == DataOneofCase.LightBlockByLocationOp)
				{
					lightBlockByLocationOp.MergeFrom(LightBlockByLocationOp);
				}
				input.ReadMessage((IMessage)(object)lightBlockByLocationOp);
				LightBlockByLocationOp = lightBlockByLocationOp;
				break;
			}
			case 90u:
			{
				MapTeleportByLocationOp mapTeleportByLocationOp = new MapTeleportByLocationOp();
				if (dataCase_ == DataOneofCase.MapTeleportByLocationOp)
				{
					mapTeleportByLocationOp.MergeFrom(MapTeleportByLocationOp);
				}
				input.ReadMessage((IMessage)(object)mapTeleportByLocationOp);
				MapTeleportByLocationOp = mapTeleportByLocationOp;
				break;
			}
			case 98u:
			{
				ChangeEventByPosOp changeEventByPosOp = new ChangeEventByPosOp();
				if (dataCase_ == DataOneofCase.ChangeEventByPosOp)
				{
					changeEventByPosOp.MergeFrom(ChangeEventByPosOp);
				}
				input.ReadMessage((IMessage)(object)changeEventByPosOp);
				ChangeEventByPosOp = changeEventByPosOp;
				break;
			}
			case 8000u:
				IncId = input.ReadInt32();
				break;
			case 8008u:
				RogueResOpType = (RogueResOpType)input.ReadEnum();
				break;
			}
		}
	}
}
