LinkedList<int> ints = new LinkedList<int>();

LinkedListNode<int> node1 = new LinkedListNode<int>(1);
LinkedListNode<int> node2 = new LinkedListNode<int>(2);
LinkedListNode<int> node3 = new LinkedListNode<int>(3);
LinkedListNode<int> node4 = new LinkedListNode<int>(4);
LinkedListNode<int> node5 = new LinkedListNode<int>(5);

ints.AddFirst(node1);
ints.AddLast(node5);
ints.AddAfter(node1, node2);
ints.AddAfter(node2, node3);
ints.AddAfter(node3, node4);

Console.WriteLine(ints);
