using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueHotEntryInfo : IMessage<RogueHotEntryInfo>, IMessage, IEquatable<RogueHotEntryInfo>, IDeepCloneable<RogueHotEntryInfo>, IBufferMessage
{
	private static readonly MessageParser<RogueHotEntryInfo> _parser = new MessageParser<RogueHotEntryInfo>((Func<RogueHotEntryInfo>)(() => new RogueHotEntryInfo()));

	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 1;

	private int instId_;

	public const int VisibleHotEntryGroupIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_visibleHotEntryGroupIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> visibleHotEntryGroupIds_ = new RepeatedField<int>();

	public const int SelectableHotEntryGroupIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_selectableHotEntryGroupIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> selectableHotEntryGroupIds_ = new RepeatedField<int>();

	public const int UnlockHotEntryGroupIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_unlockHotEntryGroupIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> unlockHotEntryGroupIds_ = new RepeatedField<int>();

	public const int VisibleRoleIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_visibleRoleIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> visibleRoleIds_ = new RepeatedField<int>();

	public const int VisiblePhantomIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_visiblePhantomIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> visiblePhantomIds_ = new RepeatedField<int>();

	public const int RoleShowLevelFieldNumber = 7;

	private int roleShowLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueHotEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> VisibleHotEntryGroupIds => visibleHotEntryGroupIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SelectableHotEntryGroupIds => selectableHotEntryGroupIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockHotEntryGroupIds => unlockHotEntryGroupIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> VisibleRoleIds => visibleRoleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> VisiblePhantomIds => visiblePhantomIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleShowLevel
	{
		get
		{
			return roleShowLevel_;
		}
		set
		{
			roleShowLevel_ = value;
		}
	}

	public static RogueHotEntryInfo Create()
	{
		return new RogueHotEntryInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueHotEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueHotEntryInfo(RogueHotEntryInfo other)
		: this()
	{
		instId_ = other.instId_;
		visibleHotEntryGroupIds_ = other.visibleHotEntryGroupIds_.Clone();
		selectableHotEntryGroupIds_ = other.selectableHotEntryGroupIds_.Clone();
		unlockHotEntryGroupIds_ = other.unlockHotEntryGroupIds_.Clone();
		visibleRoleIds_ = other.visibleRoleIds_.Clone();
		visiblePhantomIds_ = other.visiblePhantomIds_.Clone();
		roleShowLevel_ = other.roleShowLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueHotEntryInfo Clone()
	{
		return new RogueHotEntryInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueHotEntryInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueHotEntryInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (!visibleHotEntryGroupIds_.Equals(other.visibleHotEntryGroupIds_))
		{
			return false;
		}
		if (!selectableHotEntryGroupIds_.Equals(other.selectableHotEntryGroupIds_))
		{
			return false;
		}
		if (!unlockHotEntryGroupIds_.Equals(other.unlockHotEntryGroupIds_))
		{
			return false;
		}
		if (!visibleRoleIds_.Equals(other.visibleRoleIds_))
		{
			return false;
		}
		if (!visiblePhantomIds_.Equals(other.visiblePhantomIds_))
		{
			return false;
		}
		if (RoleShowLevel != other.RoleShowLevel)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		num ^= ((object)visibleHotEntryGroupIds_).GetHashCode();
		num ^= ((object)selectableHotEntryGroupIds_).GetHashCode();
		num ^= ((object)unlockHotEntryGroupIds_).GetHashCode();
		num ^= ((object)visibleRoleIds_).GetHashCode();
		num ^= ((object)visiblePhantomIds_).GetHashCode();
		if (RoleShowLevel != 0)
		{
			num ^= RoleShowLevel.GetHashCode();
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(InstId);
		}
		visibleHotEntryGroupIds_.WriteTo(ref output, _repeated_visibleHotEntryGroupIds_codec);
		selectableHotEntryGroupIds_.WriteTo(ref output, _repeated_selectableHotEntryGroupIds_codec);
		unlockHotEntryGroupIds_.WriteTo(ref output, _repeated_unlockHotEntryGroupIds_codec);
		visibleRoleIds_.WriteTo(ref output, _repeated_visibleRoleIds_codec);
		visiblePhantomIds_.WriteTo(ref output, _repeated_visiblePhantomIds_codec);
		if (RoleShowLevel != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(RoleShowLevel);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		num += visibleHotEntryGroupIds_.CalculateSize(_repeated_visibleHotEntryGroupIds_codec);
		num += selectableHotEntryGroupIds_.CalculateSize(_repeated_selectableHotEntryGroupIds_codec);
		num += unlockHotEntryGroupIds_.CalculateSize(_repeated_unlockHotEntryGroupIds_codec);
		num += visibleRoleIds_.CalculateSize(_repeated_visibleRoleIds_codec);
		num += visiblePhantomIds_.CalculateSize(_repeated_visiblePhantomIds_codec);
		if (RoleShowLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleShowLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueHotEntryInfo other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			visibleHotEntryGroupIds_.Add((IEnumerable<int>)other.visibleHotEntryGroupIds_);
			selectableHotEntryGroupIds_.Add((IEnumerable<int>)other.selectableHotEntryGroupIds_);
			unlockHotEntryGroupIds_.Add((IEnumerable<int>)other.unlockHotEntryGroupIds_);
			visibleRoleIds_.Add((IEnumerable<int>)other.visibleRoleIds_);
			visiblePhantomIds_.Add((IEnumerable<int>)other.visiblePhantomIds_);
			if (other.RoleShowLevel != 0)
			{
				RoleShowLevel = other.RoleShowLevel;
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
				InstId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				visibleHotEntryGroupIds_.AddEntriesFrom(ref input, _repeated_visibleHotEntryGroupIds_codec);
				break;
			case 24u:
			case 26u:
				selectableHotEntryGroupIds_.AddEntriesFrom(ref input, _repeated_selectableHotEntryGroupIds_codec);
				break;
			case 32u:
			case 34u:
				unlockHotEntryGroupIds_.AddEntriesFrom(ref input, _repeated_unlockHotEntryGroupIds_codec);
				break;
			case 40u:
			case 42u:
				visibleRoleIds_.AddEntriesFrom(ref input, _repeated_visibleRoleIds_codec);
				break;
			case 48u:
			case 50u:
				visiblePhantomIds_.AddEntriesFrom(ref input, _repeated_visiblePhantomIds_codec);
				break;
			case 56u:
				RoleShowLevel = input.ReadInt32();
				break;
			}
		}
	}
}
