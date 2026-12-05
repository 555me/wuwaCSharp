using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EffectiveWeekCardInfoNotify)]
public sealed class EffectiveWeekCardInfoNotify : IMessage<EffectiveWeekCardInfoNotify>, IMessage, IEquatable<EffectiveWeekCardInfoNotify>, IDeepCloneable<EffectiveWeekCardInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InfosFieldNumber = 15;

	private WeekCardInfo infos_;

	public const int WeekCardInfosFieldNumber = 4;

	private static readonly FieldCodec<WeekCardInfo> _repeated_weekCardInfos_codec = FieldCodec.ForMessage<WeekCardInfo>(34u, WeekCardInfo.Parser);

	private readonly RepeatedField<WeekCardInfo> weekCardInfos_ = new RepeatedField<WeekCardInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeekCardInfo Infos
	{
		get
		{
			return infos_;
		}
		set
		{
			infos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WeekCardInfo> WeekCardInfos => weekCardInfos_;

	public static EffectiveWeekCardInfoNotify Create()
	{
		return new EffectiveWeekCardInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EffectiveWeekCardInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EffectiveWeekCardInfoNotify(EffectiveWeekCardInfoNotify other)
		: this()
	{
		infos_ = ((other.infos_ != null) ? other.infos_.Clone() : null);
		weekCardInfos_ = other.weekCardInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EffectiveWeekCardInfoNotify Clone()
	{
		return new EffectiveWeekCardInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EffectiveWeekCardInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EffectiveWeekCardInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Infos, other.Infos))
		{
			return false;
		}
		if (!weekCardInfos_.Equals(other.weekCardInfos_))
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
		if (infos_ != null)
		{
			num ^= Infos.GetHashCode();
		}
		num ^= ((object)weekCardInfos_).GetHashCode();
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
		weekCardInfos_.WriteTo(ref output, _repeated_weekCardInfos_codec);
		if (infos_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)Infos);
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
		if (infos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Infos);
		}
		num += weekCardInfos_.CalculateSize(_repeated_weekCardInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EffectiveWeekCardInfoNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.infos_ != null)
		{
			if (infos_ == null)
			{
				Infos = new WeekCardInfo();
			}
			Infos.MergeFrom(other.Infos);
		}
		weekCardInfos_.Add((IEnumerable<WeekCardInfo>)other.weekCardInfos_);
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
			case 34u:
				weekCardInfos_.AddEntriesFrom(ref input, _repeated_weekCardInfos_codec);
				break;
			case 122u:
				if (infos_ == null)
				{
					Infos = new WeekCardInfo();
				}
				input.ReadMessage((IMessage)(object)Infos);
				break;
			}
		}
	}
}
