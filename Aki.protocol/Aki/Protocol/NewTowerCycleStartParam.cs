using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewTowerCycleStartParam : IMessage<NewTowerCycleStartParam>, IMessage, IEquatable<NewTowerCycleStartParam>, IDeepCloneable<NewTowerCycleStartParam>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int IndexFieldNumber = 2;

	private int index_;

	public const int BuffIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_buffIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> buffIds_ = new RepeatedField<int>();

	public const int RoleSaveInfosFieldNumber = 4;

	private static readonly FieldCodec<RoleSaveInfo> _repeated_roleSaveInfos_codec = FieldCodec.ForMessage<RoleSaveInfo>(34u, RoleSaveInfo.Parser);

	private readonly RepeatedField<RoleSaveInfo> roleSaveInfos_ = new RepeatedField<RoleSaveInfo>();

	public const int BurnRoleIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_burnRoleIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> burnRoleIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BuffIds => buffIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleSaveInfo> RoleSaveInfos => roleSaveInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BurnRoleIds => burnRoleIds_;

	public static NewTowerCycleStartParam Create()
	{
		return new NewTowerCycleStartParam();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerCycleStartParam()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerCycleStartParam(NewTowerCycleStartParam other)
		: this()
	{
		levelId_ = other.levelId_;
		index_ = other.index_;
		buffIds_ = other.buffIds_.Clone();
		roleSaveInfos_ = other.roleSaveInfos_.Clone();
		burnRoleIds_ = other.burnRoleIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerCycleStartParam Clone()
	{
		return new NewTowerCycleStartParam(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerCycleStartParam);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerCycleStartParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (!buffIds_.Equals(other.buffIds_))
		{
			return false;
		}
		if (!roleSaveInfos_.Equals(other.roleSaveInfos_))
		{
			return false;
		}
		if (!burnRoleIds_.Equals(other.burnRoleIds_))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		num ^= ((object)buffIds_).GetHashCode();
		num ^= ((object)roleSaveInfos_).GetHashCode();
		num ^= ((object)burnRoleIds_).GetHashCode();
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
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelId);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Index);
		}
		buffIds_.WriteTo(ref output, _repeated_buffIds_codec);
		roleSaveInfos_.WriteTo(ref output, _repeated_roleSaveInfos_codec);
		burnRoleIds_.WriteTo(ref output, _repeated_burnRoleIds_codec);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		num += buffIds_.CalculateSize(_repeated_buffIds_codec);
		num += roleSaveInfos_.CalculateSize(_repeated_roleSaveInfos_codec);
		num += burnRoleIds_.CalculateSize(_repeated_burnRoleIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerCycleStartParam other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			buffIds_.Add((IEnumerable<int>)other.buffIds_);
			roleSaveInfos_.Add((IEnumerable<RoleSaveInfo>)other.roleSaveInfos_);
			burnRoleIds_.Add((IEnumerable<int>)other.burnRoleIds_);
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
				LevelId = input.ReadInt32();
				break;
			case 16u:
				Index = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				buffIds_.AddEntriesFrom(ref input, _repeated_buffIds_codec);
				break;
			case 34u:
				roleSaveInfos_.AddEntriesFrom(ref input, _repeated_roleSaveInfos_codec);
				break;
			case 40u:
			case 42u:
				burnRoleIds_.AddEntriesFrom(ref input, _repeated_burnRoleIds_codec);
				break;
			}
		}
	}
}
