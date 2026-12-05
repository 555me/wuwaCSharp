using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MowTowerLevelsInfoUpdateNotify)]
public sealed class MowTowerLevelsInfoUpdateNotify : IMessage<MowTowerLevelsInfoUpdateNotify>, IMessage, IEquatable<MowTowerLevelsInfoUpdateNotify>, IDeepCloneable<MowTowerLevelsInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MowTowerLevelsInfosFieldNumber = 13;

	private static readonly FieldCodec<MowTowerLevelsInfo> _repeated_mowTowerLevelsInfos_codec = FieldCodec.ForMessage<MowTowerLevelsInfo>(106u, MowTowerLevelsInfo.Parser);

	private readonly RepeatedField<MowTowerLevelsInfo> mowTowerLevelsInfos_ = new RepeatedField<MowTowerLevelsInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MowTowerLevelsInfo> MowTowerLevelsInfos => mowTowerLevelsInfos_;

	public static MowTowerLevelsInfoUpdateNotify Create()
	{
		return new MowTowerLevelsInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerLevelsInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerLevelsInfoUpdateNotify(MowTowerLevelsInfoUpdateNotify other)
		: this()
	{
		mowTowerLevelsInfos_ = other.mowTowerLevelsInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerLevelsInfoUpdateNotify Clone()
	{
		return new MowTowerLevelsInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MowTowerLevelsInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MowTowerLevelsInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!mowTowerLevelsInfos_.Equals(other.mowTowerLevelsInfos_))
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
		num ^= ((object)mowTowerLevelsInfos_).GetHashCode();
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
		mowTowerLevelsInfos_.WriteTo(ref output, _repeated_mowTowerLevelsInfos_codec);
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
		num += mowTowerLevelsInfos_.CalculateSize(_repeated_mowTowerLevelsInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MowTowerLevelsInfoUpdateNotify other)
	{
		if (other != null)
		{
			mowTowerLevelsInfos_.Add((IEnumerable<MowTowerLevelsInfo>)other.mowTowerLevelsInfos_);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				mowTowerLevelsInfos_.AddEntriesFrom(ref input, _repeated_mowTowerLevelsInfos_codec);
			}
		}
	}
}
