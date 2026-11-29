using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueTowerTrialSelectBossNotify)]
public sealed class RogueTowerTrialSelectBossNotify : IMessage<RogueTowerTrialSelectBossNotify>, IMessage, IEquatable<RogueTowerTrialSelectBossNotify>, IDeepCloneable<RogueTowerTrialSelectBossNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BossInfosFieldNumber = 10;

	private static readonly FieldCodec<RogueTowerTrialBossInfo> _repeated_bossInfos_codec = FieldCodec.ForMessage<RogueTowerTrialBossInfo>(82u, RogueTowerTrialBossInfo.Parser);

	private readonly RepeatedField<RogueTowerTrialBossInfo> bossInfos_ = new RepeatedField<RogueTowerTrialBossInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueTowerTrialBossInfo> BossInfos => bossInfos_;

	public static RogueTowerTrialSelectBossNotify Create()
	{
		return new RogueTowerTrialSelectBossNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueTowerTrialSelectBossNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueTowerTrialSelectBossNotify(RogueTowerTrialSelectBossNotify other)
		: this()
	{
		bossInfos_ = other.bossInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueTowerTrialSelectBossNotify Clone()
	{
		return new RogueTowerTrialSelectBossNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueTowerTrialSelectBossNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueTowerTrialSelectBossNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!bossInfos_.Equals(other.bossInfos_))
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
		num ^= ((object)bossInfos_).GetHashCode();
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
		bossInfos_.WriteTo(ref output, _repeated_bossInfos_codec);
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
		num += bossInfos_.CalculateSize(_repeated_bossInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueTowerTrialSelectBossNotify other)
	{
		if (other != null)
		{
			bossInfos_.Add((IEnumerable<RogueTowerTrialBossInfo>)other.bossInfos_);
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
			if (num != 82)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				bossInfos_.AddEntriesFrom(ref input, _repeated_bossInfos_codec);
			}
		}
	}
}
