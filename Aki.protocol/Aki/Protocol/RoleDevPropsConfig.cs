using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleDevPropsConfig : IMessage<RoleDevPropsConfig>, IMessage, IEquatable<RoleDevPropsConfig>, IDeepCloneable<RoleDevPropsConfig>, IBufferMessage
{
	private static readonly MessageParser<RoleDevPropsConfig> _parser = new MessageParser<RoleDevPropsConfig>((Func<RoleDevPropsConfig>)(() => new RoleDevPropsConfig()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int ProspectBeginTimeFieldNumber = 2;

	private long prospectBeginTime_;

	public const int ProspectEndTimeFieldNumber = 3;

	private long prospectEndTime_;

	public const int TypeIdFieldNumber = 4;

	private int typeId_;

	public const int GachaIdFieldNumber = 5;

	private int gachaId_;

	public const int SpecialGachaPairFieldNumber = 6;

	private static readonly FieldCodec<SpecialGachaPair> _repeated_specialGachaPair_codec = FieldCodec.ForMessage<SpecialGachaPair>(50u, Aki.Protocol.SpecialGachaPair.Parser);

	private readonly RepeatedField<SpecialGachaPair> specialGachaPair_ = new RepeatedField<SpecialGachaPair>();

	public const int SortIdFieldNumber = 7;

	private int sortId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleDevPropsConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ProspectBeginTime
	{
		get
		{
			return prospectBeginTime_;
		}
		set
		{
			prospectBeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ProspectEndTime
	{
		get
		{
			return prospectEndTime_;
		}
		set
		{
			prospectEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TypeId
	{
		get
		{
			return typeId_;
		}
		set
		{
			typeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GachaId
	{
		get
		{
			return gachaId_;
		}
		set
		{
			gachaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SpecialGachaPair> SpecialGachaPair => specialGachaPair_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SortId
	{
		get
		{
			return sortId_;
		}
		set
		{
			sortId_ = value;
		}
	}

	public static RoleDevPropsConfig Create()
	{
		return new RoleDevPropsConfig();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleDevPropsConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleDevPropsConfig(RoleDevPropsConfig other)
		: this()
	{
		id_ = other.id_;
		prospectBeginTime_ = other.prospectBeginTime_;
		prospectEndTime_ = other.prospectEndTime_;
		typeId_ = other.typeId_;
		gachaId_ = other.gachaId_;
		specialGachaPair_ = other.specialGachaPair_.Clone();
		sortId_ = other.sortId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleDevPropsConfig Clone()
	{
		return new RoleDevPropsConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleDevPropsConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleDevPropsConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (ProspectBeginTime != other.ProspectBeginTime)
		{
			return false;
		}
		if (ProspectEndTime != other.ProspectEndTime)
		{
			return false;
		}
		if (TypeId != other.TypeId)
		{
			return false;
		}
		if (GachaId != other.GachaId)
		{
			return false;
		}
		if (!specialGachaPair_.Equals(other.specialGachaPair_))
		{
			return false;
		}
		if (SortId != other.SortId)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (ProspectBeginTime != 0L)
		{
			num ^= ProspectBeginTime.GetHashCode();
		}
		if (ProspectEndTime != 0L)
		{
			num ^= ProspectEndTime.GetHashCode();
		}
		if (TypeId != 0)
		{
			num ^= TypeId.GetHashCode();
		}
		if (GachaId != 0)
		{
			num ^= GachaId.GetHashCode();
		}
		num ^= ((object)specialGachaPair_).GetHashCode();
		if (SortId != 0)
		{
			num ^= SortId.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (ProspectBeginTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(ProspectBeginTime);
		}
		if (ProspectEndTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(ProspectEndTime);
		}
		if (TypeId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TypeId);
		}
		if (GachaId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(GachaId);
		}
		specialGachaPair_.WriteTo(ref output, _repeated_specialGachaPair_codec);
		if (SortId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(SortId);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (ProspectBeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ProspectBeginTime);
		}
		if (ProspectEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ProspectEndTime);
		}
		if (TypeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TypeId);
		}
		if (GachaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GachaId);
		}
		num += specialGachaPair_.CalculateSize(_repeated_specialGachaPair_codec);
		if (SortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleDevPropsConfig other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.ProspectBeginTime != 0L)
			{
				ProspectBeginTime = other.ProspectBeginTime;
			}
			if (other.ProspectEndTime != 0L)
			{
				ProspectEndTime = other.ProspectEndTime;
			}
			if (other.TypeId != 0)
			{
				TypeId = other.TypeId;
			}
			if (other.GachaId != 0)
			{
				GachaId = other.GachaId;
			}
			specialGachaPair_.Add((IEnumerable<SpecialGachaPair>)other.specialGachaPair_);
			if (other.SortId != 0)
			{
				SortId = other.SortId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 8u:
				Id = input.ReadInt32();
				break;
			case 16u:
				ProspectBeginTime = input.ReadInt64();
				break;
			case 24u:
				ProspectEndTime = input.ReadInt64();
				break;
			case 32u:
				TypeId = input.ReadInt32();
				break;
			case 40u:
				GachaId = input.ReadInt32();
				break;
			case 50u:
				specialGachaPair_.AddEntriesFrom(ref input, _repeated_specialGachaPair_codec);
				break;
			case 56u:
				SortId = input.ReadInt32();
				break;
			}
		}
	}
}
