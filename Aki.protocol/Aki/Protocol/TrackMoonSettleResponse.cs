using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrackMoonSettleResponse)]
public sealed class TrackMoonSettleResponse : IMessage<TrackMoonSettleResponse>, IMessage, IEquatable<TrackMoonSettleResponse>, IDeepCloneable<TrackMoonSettleResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 15;

	private ErrorCode errorCode_;

	public const int PopularTotalFieldNumber = 5;

	private int popularTotal_;

	public const int GoldTotalFieldNumber = 12;

	private int goldTotal_;

	public const int WishTotalFieldNumber = 6;

	private int wishTotal_;

	public const int EntrustDoFieldNumber = 3;

	private int entrustDo_;

	public const int EntrustDoMostFieldNumber = 14;

	private SettleInfo entrustDoMost_;

	public const int AlwaysRoleIdFieldNumber = 8;

	private SettleInfo alwaysRoleId_;

	public const int MostLikeRoleFieldNumber = 7;

	private SettleInfo mostLikeRole_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PopularTotal
	{
		get
		{
			return popularTotal_;
		}
		set
		{
			popularTotal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GoldTotal
	{
		get
		{
			return goldTotal_;
		}
		set
		{
			goldTotal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WishTotal
	{
		get
		{
			return wishTotal_;
		}
		set
		{
			wishTotal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntrustDo
	{
		get
		{
			return entrustDo_;
		}
		set
		{
			entrustDo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SettleInfo EntrustDoMost
	{
		get
		{
			return entrustDoMost_;
		}
		set
		{
			entrustDoMost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SettleInfo AlwaysRoleId
	{
		get
		{
			return alwaysRoleId_;
		}
		set
		{
			alwaysRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SettleInfo MostLikeRole
	{
		get
		{
			return mostLikeRole_;
		}
		set
		{
			mostLikeRole_ = value;
		}
	}

	public static TrackMoonSettleResponse Create()
	{
		return new TrackMoonSettleResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonSettleResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonSettleResponse(TrackMoonSettleResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		popularTotal_ = other.popularTotal_;
		goldTotal_ = other.goldTotal_;
		wishTotal_ = other.wishTotal_;
		entrustDo_ = other.entrustDo_;
		entrustDoMost_ = ((other.entrustDoMost_ != null) ? other.entrustDoMost_.Clone() : null);
		alwaysRoleId_ = ((other.alwaysRoleId_ != null) ? other.alwaysRoleId_.Clone() : null);
		mostLikeRole_ = ((other.mostLikeRole_ != null) ? other.mostLikeRole_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonSettleResponse Clone()
	{
		return new TrackMoonSettleResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackMoonSettleResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackMoonSettleResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (PopularTotal != other.PopularTotal)
		{
			return false;
		}
		if (GoldTotal != other.GoldTotal)
		{
			return false;
		}
		if (WishTotal != other.WishTotal)
		{
			return false;
		}
		if (EntrustDo != other.EntrustDo)
		{
			return false;
		}
		if (!object.Equals(EntrustDoMost, other.EntrustDoMost))
		{
			return false;
		}
		if (!object.Equals(AlwaysRoleId, other.AlwaysRoleId))
		{
			return false;
		}
		if (!object.Equals(MostLikeRole, other.MostLikeRole))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (PopularTotal != 0)
		{
			num ^= PopularTotal.GetHashCode();
		}
		if (GoldTotal != 0)
		{
			num ^= GoldTotal.GetHashCode();
		}
		if (WishTotal != 0)
		{
			num ^= WishTotal.GetHashCode();
		}
		if (EntrustDo != 0)
		{
			num ^= EntrustDo.GetHashCode();
		}
		if (entrustDoMost_ != null)
		{
			num ^= EntrustDoMost.GetHashCode();
		}
		if (alwaysRoleId_ != null)
		{
			num ^= AlwaysRoleId.GetHashCode();
		}
		if (mostLikeRole_ != null)
		{
			num ^= MostLikeRole.GetHashCode();
		}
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
		if (EntrustDo != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(EntrustDo);
		}
		if (PopularTotal != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(PopularTotal);
		}
		if (WishTotal != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(WishTotal);
		}
		if (mostLikeRole_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)MostLikeRole);
		}
		if (alwaysRoleId_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)AlwaysRoleId);
		}
		if (GoldTotal != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(GoldTotal);
		}
		if (entrustDoMost_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)EntrustDoMost);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)ErrorCode);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (PopularTotal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PopularTotal);
		}
		if (GoldTotal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GoldTotal);
		}
		if (WishTotal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WishTotal);
		}
		if (EntrustDo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntrustDo);
		}
		if (entrustDoMost_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntrustDoMost);
		}
		if (alwaysRoleId_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AlwaysRoleId);
		}
		if (mostLikeRole_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MostLikeRole);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrackMoonSettleResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.PopularTotal != 0)
		{
			PopularTotal = other.PopularTotal;
		}
		if (other.GoldTotal != 0)
		{
			GoldTotal = other.GoldTotal;
		}
		if (other.WishTotal != 0)
		{
			WishTotal = other.WishTotal;
		}
		if (other.EntrustDo != 0)
		{
			EntrustDo = other.EntrustDo;
		}
		if (other.entrustDoMost_ != null)
		{
			if (entrustDoMost_ == null)
			{
				EntrustDoMost = new SettleInfo();
			}
			EntrustDoMost.MergeFrom(other.EntrustDoMost);
		}
		if (other.alwaysRoleId_ != null)
		{
			if (alwaysRoleId_ == null)
			{
				AlwaysRoleId = new SettleInfo();
			}
			AlwaysRoleId.MergeFrom(other.AlwaysRoleId);
		}
		if (other.mostLikeRole_ != null)
		{
			if (mostLikeRole_ == null)
			{
				MostLikeRole = new SettleInfo();
			}
			MostLikeRole.MergeFrom(other.MostLikeRole);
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
			case 24u:
				EntrustDo = input.ReadInt32();
				break;
			case 40u:
				PopularTotal = input.ReadInt32();
				break;
			case 48u:
				WishTotal = input.ReadInt32();
				break;
			case 58u:
				if (mostLikeRole_ == null)
				{
					MostLikeRole = new SettleInfo();
				}
				input.ReadMessage((IMessage)(object)MostLikeRole);
				break;
			case 66u:
				if (alwaysRoleId_ == null)
				{
					AlwaysRoleId = new SettleInfo();
				}
				input.ReadMessage((IMessage)(object)AlwaysRoleId);
				break;
			case 96u:
				GoldTotal = input.ReadInt32();
				break;
			case 114u:
				if (entrustDoMost_ == null)
				{
					EntrustDoMost = new SettleInfo();
				}
				input.ReadMessage((IMessage)(object)EntrustDoMost);
				break;
			case 120u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
