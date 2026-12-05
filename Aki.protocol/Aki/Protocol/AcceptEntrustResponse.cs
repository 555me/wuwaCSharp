using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AcceptEntrustResponse)]
public sealed class AcceptEntrustResponse : IMessage<AcceptEntrustResponse>, IMessage, IEquatable<AcceptEntrustResponse>, IDeepCloneable<AcceptEntrustResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TriggerIdeaFieldNumber = 13;

	private bool triggerIdea_;

	public const int EvaluationLevelFieldNumber = 15;

	private int evaluationLevel_;

	public const int RoleProperSettleFieldNumber = 4;

	private static readonly FieldCodec<RoleProperSettle> _repeated_roleProperSettle_codec = FieldCodec.ForMessage<RoleProperSettle>(34u, Aki.Protocol.RoleProperSettle.Parser);

	private readonly RepeatedField<RoleProperSettle> roleProperSettle_ = new RepeatedField<RoleProperSettle>();

	public const int RoleGoodsFieldNumber = 14;

	private static readonly FieldCodec<RoleGood> _repeated_roleGoods_codec = FieldCodec.ForMessage<RoleGood>(114u, RoleGood.Parser);

	private readonly RepeatedField<RoleGood> roleGoods_ = new RepeatedField<RoleGood>();

	public const int GoldFieldNumber = 8;

	private int gold_;

	public const int WishFieldNumber = 7;

	private int wish_;

	public const int HeatFieldNumber = 12;

	private int heat_;

	public const int TriggerIdeaRoleFieldNumber = 5;

	private int triggerIdeaRole_;

	public const int AddEntrustFieldNumber = 1;

	private EntrustInfo addEntrust_;

	public const int ErrorCodeFieldNumber = 2;

	private ErrorCode errorCode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool TriggerIdea
	{
		get
		{
			return triggerIdea_;
		}
		set
		{
			triggerIdea_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EvaluationLevel
	{
		get
		{
			return evaluationLevel_;
		}
		set
		{
			evaluationLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleProperSettle> RoleProperSettle => roleProperSettle_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleGood> RoleGoods => roleGoods_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Gold
	{
		get
		{
			return gold_;
		}
		set
		{
			gold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Wish
	{
		get
		{
			return wish_;
		}
		set
		{
			wish_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Heat
	{
		get
		{
			return heat_;
		}
		set
		{
			heat_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TriggerIdeaRole
	{
		get
		{
			return triggerIdeaRole_;
		}
		set
		{
			triggerIdeaRole_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntrustInfo AddEntrust
	{
		get
		{
			return addEntrust_;
		}
		set
		{
			addEntrust_ = value;
		}
	}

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

	public static AcceptEntrustResponse Create()
	{
		return new AcceptEntrustResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AcceptEntrustResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AcceptEntrustResponse(AcceptEntrustResponse other)
		: this()
	{
		triggerIdea_ = other.triggerIdea_;
		evaluationLevel_ = other.evaluationLevel_;
		roleProperSettle_ = other.roleProperSettle_.Clone();
		roleGoods_ = other.roleGoods_.Clone();
		gold_ = other.gold_;
		wish_ = other.wish_;
		heat_ = other.heat_;
		triggerIdeaRole_ = other.triggerIdeaRole_;
		addEntrust_ = ((other.addEntrust_ != null) ? other.addEntrust_.Clone() : null);
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AcceptEntrustResponse Clone()
	{
		return new AcceptEntrustResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AcceptEntrustResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AcceptEntrustResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TriggerIdea != other.TriggerIdea)
		{
			return false;
		}
		if (EvaluationLevel != other.EvaluationLevel)
		{
			return false;
		}
		if (!roleProperSettle_.Equals(other.roleProperSettle_))
		{
			return false;
		}
		if (!roleGoods_.Equals(other.roleGoods_))
		{
			return false;
		}
		if (Gold != other.Gold)
		{
			return false;
		}
		if (Wish != other.Wish)
		{
			return false;
		}
		if (Heat != other.Heat)
		{
			return false;
		}
		if (TriggerIdeaRole != other.TriggerIdeaRole)
		{
			return false;
		}
		if (!object.Equals(AddEntrust, other.AddEntrust))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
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
		if (TriggerIdea)
		{
			num ^= TriggerIdea.GetHashCode();
		}
		if (EvaluationLevel != 0)
		{
			num ^= EvaluationLevel.GetHashCode();
		}
		num ^= ((object)roleProperSettle_).GetHashCode();
		num ^= ((object)roleGoods_).GetHashCode();
		if (Gold != 0)
		{
			num ^= Gold.GetHashCode();
		}
		if (Wish != 0)
		{
			num ^= Wish.GetHashCode();
		}
		if (Heat != 0)
		{
			num ^= Heat.GetHashCode();
		}
		if (TriggerIdeaRole != 0)
		{
			num ^= TriggerIdeaRole.GetHashCode();
		}
		if (addEntrust_ != null)
		{
			num ^= AddEntrust.GetHashCode();
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (addEntrust_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)AddEntrust);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ErrorCode);
		}
		roleProperSettle_.WriteTo(ref output, _repeated_roleProperSettle_codec);
		if (TriggerIdeaRole != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(TriggerIdeaRole);
		}
		if (Wish != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Wish);
		}
		if (Gold != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(Gold);
		}
		if (Heat != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Heat);
		}
		if (TriggerIdea)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(TriggerIdea);
		}
		roleGoods_.WriteTo(ref output, _repeated_roleGoods_codec);
		if (EvaluationLevel != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(EvaluationLevel);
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
		if (TriggerIdea)
		{
			num += 2;
		}
		if (EvaluationLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EvaluationLevel);
		}
		num += roleProperSettle_.CalculateSize(_repeated_roleProperSettle_codec);
		num += roleGoods_.CalculateSize(_repeated_roleGoods_codec);
		if (Gold != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Gold);
		}
		if (Wish != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Wish);
		}
		if (Heat != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Heat);
		}
		if (TriggerIdeaRole != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerIdeaRole);
		}
		if (addEntrust_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AddEntrust);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AcceptEntrustResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TriggerIdea)
		{
			TriggerIdea = other.TriggerIdea;
		}
		if (other.EvaluationLevel != 0)
		{
			EvaluationLevel = other.EvaluationLevel;
		}
		roleProperSettle_.Add((IEnumerable<RoleProperSettle>)other.roleProperSettle_);
		roleGoods_.Add((IEnumerable<RoleGood>)other.roleGoods_);
		if (other.Gold != 0)
		{
			Gold = other.Gold;
		}
		if (other.Wish != 0)
		{
			Wish = other.Wish;
		}
		if (other.Heat != 0)
		{
			Heat = other.Heat;
		}
		if (other.TriggerIdeaRole != 0)
		{
			TriggerIdeaRole = other.TriggerIdeaRole;
		}
		if (other.addEntrust_ != null)
		{
			if (addEntrust_ == null)
			{
				AddEntrust = new EntrustInfo();
			}
			AddEntrust.MergeFrom(other.AddEntrust);
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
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
				if (addEntrust_ == null)
				{
					AddEntrust = new EntrustInfo();
				}
				input.ReadMessage((IMessage)(object)AddEntrust);
				break;
			case 16u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 34u:
				roleProperSettle_.AddEntriesFrom(ref input, _repeated_roleProperSettle_codec);
				break;
			case 40u:
				TriggerIdeaRole = input.ReadInt32();
				break;
			case 56u:
				Wish = input.ReadInt32();
				break;
			case 64u:
				Gold = input.ReadInt32();
				break;
			case 96u:
				Heat = input.ReadInt32();
				break;
			case 104u:
				TriggerIdea = input.ReadBool();
				break;
			case 114u:
				roleGoods_.AddEntriesFrom(ref input, _repeated_roleGoods_codec);
				break;
			case 120u:
				EvaluationLevel = input.ReadInt32();
				break;
			}
		}
	}
}
