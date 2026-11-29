using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlFighterInfo : IMessage<DangoBrawlFighterInfo>, IMessage, IEquatable<DangoBrawlFighterInfo>, IDeepCloneable<DangoBrawlFighterInfo>, IBufferMessage
{
	private static readonly MessageParser<DangoBrawlFighterInfo> _parser = new MessageParser<DangoBrawlFighterInfo>((Func<DangoBrawlFighterInfo>)(() => new DangoBrawlFighterInfo()));

	private UnknownFieldSet _unknownFields;

	public const int FighterUIdFieldNumber = 1;

	private int fighterUId_;

	public const int CampFieldNumber = 2;

	private DangoBrawlFightCamp camp_;

	public const int RoleConfigIdFieldNumber = 3;

	private int roleConfigId_;

	public const int InitFinalAttrsFieldNumber = 4;

	private static readonly Codec<int, int> _map_initFinalAttrs_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 34u);

	private readonly MapField<int, int> initFinalAttrs_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DangoBrawlFighterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FighterUId
	{
		get
		{
			return fighterUId_;
		}
		set
		{
			fighterUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightCamp Camp
	{
		get
		{
			return camp_;
		}
		set
		{
			camp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleConfigId
	{
		get
		{
			return roleConfigId_;
		}
		set
		{
			roleConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> InitFinalAttrs => initFinalAttrs_;

	public static DangoBrawlFighterInfo Create()
	{
		return new DangoBrawlFighterInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFighterInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFighterInfo(DangoBrawlFighterInfo other)
		: this()
	{
		fighterUId_ = other.fighterUId_;
		camp_ = other.camp_;
		roleConfigId_ = other.roleConfigId_;
		initFinalAttrs_ = other.initFinalAttrs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFighterInfo Clone()
	{
		return new DangoBrawlFighterInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlFighterInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlFighterInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FighterUId != other.FighterUId)
		{
			return false;
		}
		if (Camp != other.Camp)
		{
			return false;
		}
		if (RoleConfigId != other.RoleConfigId)
		{
			return false;
		}
		if (!InitFinalAttrs.Equals(other.InitFinalAttrs))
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
		if (FighterUId != 0)
		{
			num ^= FighterUId.GetHashCode();
		}
		if (Camp != DangoBrawlFightCamp.Player)
		{
			num ^= Camp.GetHashCode();
		}
		if (RoleConfigId != 0)
		{
			num ^= RoleConfigId.GetHashCode();
		}
		num ^= ((object)InitFinalAttrs).GetHashCode();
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
		if (FighterUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FighterUId);
		}
		if (Camp != DangoBrawlFightCamp.Player)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Camp);
		}
		if (RoleConfigId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RoleConfigId);
		}
		initFinalAttrs_.WriteTo(ref output, _map_initFinalAttrs_codec);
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
		if (FighterUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FighterUId);
		}
		if (Camp != DangoBrawlFightCamp.Player)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Camp);
		}
		if (RoleConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleConfigId);
		}
		num += initFinalAttrs_.CalculateSize(_map_initFinalAttrs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlFighterInfo other)
	{
		if (other != null)
		{
			if (other.FighterUId != 0)
			{
				FighterUId = other.FighterUId;
			}
			if (other.Camp != DangoBrawlFightCamp.Player)
			{
				Camp = other.Camp;
			}
			if (other.RoleConfigId != 0)
			{
				RoleConfigId = other.RoleConfigId;
			}
			initFinalAttrs_.MergeFrom((IDictionary<int, int>)other.initFinalAttrs_);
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
				FighterUId = input.ReadInt32();
				break;
			case 16u:
				Camp = (DangoBrawlFightCamp)input.ReadEnum();
				break;
			case 24u:
				RoleConfigId = input.ReadInt32();
				break;
			case 34u:
				initFinalAttrs_.AddEntriesFrom(ref input, _map_initFinalAttrs_codec);
				break;
			}
		}
	}
}
