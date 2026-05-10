namespace leetcode
{

    //Definition for singly-linked list.
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }

    public class Solution
    {
        public ListNode AddTwoNumbers(ListNode l1, ListNode l2)
        {
            var _listNode = new ListNode();
            while (l1.next != null)
            {
                _listNode.next = new ListNode(l1.val + l2.val);
                l1 = l1.next;
                l2 = l2.next;
            }
            return _listNode;
        }
    }
}