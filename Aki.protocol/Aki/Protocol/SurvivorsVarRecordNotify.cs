using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SurvivorsVarRecordNotify)]
public sealed class SurvivorsVarRecordNotify : IMessage<SurvivorsVarRecordNotify>, IMessage, IEquatable<SurvivorsVarRecordNotify>, IDeepCloneable<SurvivorsVarRecordNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int VariableKeyNamesFieldNumber = 15;

	private static readonly Codec<string, string> _map_variableKeyNames_codec = new Codec<string, string>(FieldCodec.ForString(10u, ""), FieldCodec.ForString(18u, ""), 122u);

	private readonly MapField<string, string> variableKeyNames_ = new MapField<string, string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, string> VariableKeyNames => variableKeyNames_;

	public static SurvivorsVarRecordNotify Create()
	{
		return new SurvivorsVarRecordNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsVarRecordNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsVarRecordNotify(SurvivorsVarRecordNotify other)
		: this()
	{
		variableKeyNames_ = other.variableKeyNames_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsVarRecordNotify Clone()
	{
		return new SurvivorsVarRecordNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsVarRecordNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsVarRecordNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!VariableKeyNames.Equals(other.VariableKeyNames))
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
		num ^= ((object)VariableKeyNames).GetHashCode();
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
		variableKeyNames_.WriteTo(ref output, _map_variableKeyNames_codec);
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
		num += variableKeyNames_.CalculateSize(_map_variableKeyNames_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsVarRecordNotify other)
	{
		if (other != null)
		{
			variableKeyNames_.MergeFrom((IDictionary<string, string>)other.variableKeyNames_);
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
			if (num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				variableKeyNames_.AddEntriesFrom(ref input, _map_variableKeyNames_codec);
			}
		}
	}
}
