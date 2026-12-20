using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResGridDataUpdateNotify)]
public sealed class RogueResGridDataUpdateNotify : IMessage<RogueResGridDataUpdateNotify>, IMessage, IEquatable<RogueResGridDataUpdateNotify>, IDeepCloneable<RogueResGridDataUpdateNotify>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		PlayerIndex = 8,
		LightBlockByLocation = 12
	}

	private UnknownFieldSet _unknownFields;

	public const int RogueResGridDataDictFieldNumber = 11;

	private static readonly Codec<int, RogueResGridData> _map_rogueResGridDataDict_codec = new Codec<int, RogueResGridData>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<RogueResGridData>(18u, RogueResGridData.Parser), 90u);

	private readonly MapField<int, RogueResGridData> rogueResGridDataDict_ = new MapField<int, RogueResGridData>();

	public const int ReasonFieldNumber = 9;

	private GridDataUpdateReason reason_;

	public const int PlayerIndexFieldNumber = 8;

	public const int LightBlockByLocationFieldNumber = 12;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, RogueResGridData> RogueResGridDataDict => rogueResGridDataDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridDataUpdateReason Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerIndex
	{
		get
		{
			if (!HasPlayerIndex)
			{
				return 0;
			}
			return (int)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = DataOneofCase.PlayerIndex;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPlayerIndex => dataCase_ == DataOneofCase.PlayerIndex;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LightBlockByLocationParam LightBlockByLocation
	{
		get
		{
			if (dataCase_ != DataOneofCase.LightBlockByLocation)
			{
				return null;
			}
			return (LightBlockByLocationParam)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.LightBlockByLocation : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static RogueResGridDataUpdateNotify Create()
	{
		return new RogueResGridDataUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGridDataUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGridDataUpdateNotify(RogueResGridDataUpdateNotify other)
		: this()
	{
		rogueResGridDataDict_ = other.rogueResGridDataDict_.Clone();
		reason_ = other.reason_;
		switch (other.DataCase)
		{
		case DataOneofCase.PlayerIndex:
			PlayerIndex = other.PlayerIndex;
			break;
		case DataOneofCase.LightBlockByLocation:
			LightBlockByLocation = other.LightBlockByLocation.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGridDataUpdateNotify Clone()
	{
		return new RogueResGridDataUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPlayerIndex()
	{
		if (HasPlayerIndex)
		{
			ClearData();
		}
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
		return Equals(other as RogueResGridDataUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResGridDataUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!RogueResGridDataDict.Equals(other.RogueResGridDataDict))
		{
			return false;
		}
		if (Reason != other.Reason)
		{
			return false;
		}
		if (PlayerIndex != other.PlayerIndex)
		{
			return false;
		}
		if (!object.Equals(LightBlockByLocation, other.LightBlockByLocation))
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
		num ^= ((object)RogueResGridDataDict).GetHashCode();
		if (Reason != GridDataUpdateReason.GridUpdate)
		{
			num ^= Reason.GetHashCode();
		}
		if (HasPlayerIndex)
		{
			num ^= PlayerIndex.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.LightBlockByLocation)
		{
			num ^= LightBlockByLocation.GetHashCode();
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
		if (HasPlayerIndex)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(PlayerIndex);
		}
		if (Reason != GridDataUpdateReason.GridUpdate)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)Reason);
		}
		rogueResGridDataDict_.WriteTo(ref output, _map_rogueResGridDataDict_codec);
		if (dataCase_ == DataOneofCase.LightBlockByLocation)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)LightBlockByLocation);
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
		num += rogueResGridDataDict_.CalculateSize(_map_rogueResGridDataDict_codec);
		if (Reason != GridDataUpdateReason.GridUpdate)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (HasPlayerIndex)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerIndex);
		}
		if (dataCase_ == DataOneofCase.LightBlockByLocation)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LightBlockByLocation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResGridDataUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		rogueResGridDataDict_.MergeFrom((IDictionary<int, RogueResGridData>)other.rogueResGridDataDict_);
		if (other.Reason != GridDataUpdateReason.GridUpdate)
		{
			Reason = other.Reason;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.PlayerIndex:
			PlayerIndex = other.PlayerIndex;
			break;
		case DataOneofCase.LightBlockByLocation:
			if (LightBlockByLocation == null)
			{
				LightBlockByLocation = new LightBlockByLocationParam();
			}
			LightBlockByLocation.MergeFrom(other.LightBlockByLocation);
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
			case 64u:
				PlayerIndex = input.ReadInt32();
				break;
			case 72u:
				Reason = (GridDataUpdateReason)input.ReadEnum();
				break;
			case 90u:
				rogueResGridDataDict_.AddEntriesFrom(ref input, _map_rogueResGridDataDict_codec);
				break;
			case 98u:
			{
				LightBlockByLocationParam lightBlockByLocationParam = new LightBlockByLocationParam();
				if (dataCase_ == DataOneofCase.LightBlockByLocation)
				{
					lightBlockByLocationParam.MergeFrom(LightBlockByLocation);
				}
				input.ReadMessage((IMessage)(object)lightBlockByLocationParam);
				LightBlockByLocation = lightBlockByLocationParam;
				break;
			}
			}
		}
	}
}
