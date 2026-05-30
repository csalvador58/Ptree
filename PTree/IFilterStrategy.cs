using System;

namespace PTree;

public interface IFilterStrategy
{
	string Name { get; }
	bool IsMatch(string name);
	
}
