using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Enqueue A (2), B (5), C (5), D (1), E (9). The highest priority (E) is at the back, and B and C tie at priority 5. Dequeue all five items.
    // Expected Result: E, B, C, A, D
    // Defect(s) Found: Expected E, actual C. There were 3 defects in Dequeue: the search loop stopped one item early (index < Count - 1), so the last item was never checked; the comparison used >= instead of >, so on a tie the item further back won instead of the one closest to the front, and the item was never removed from the queue, so the same value came out again.
    public void TestPriorityQueue_1()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("A", 2);
        priorityQueue.Enqueue("B", 5);
        priorityQueue.Enqueue("C", 5);
        priorityQueue.Enqueue("D", 1);
        priorityQueue.Enqueue("E", 9);

        Assert.AreEqual("E", priorityQueue.Dequeue());
        Assert.AreEqual("B", priorityQueue.Dequeue());
        Assert.AreEqual("C", priorityQueue.Dequeue());
        Assert.AreEqual("A", priorityQueue.Dequeue());
        Assert.AreEqual("D", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Dequeue from a brand new empty queue. Then enqueue A (1), dequeue it, and try to dequeue again.
    // Expected Result: Both empty dequeues throw an InvalidOperationException with the message "The queue is empty." The dequeue in between returns A.
    // Defect(s) Found: The first empty check passed. The second dequeue did not throw, because Dequeue never removed A from the queue, so the queue was never empty.
    public void TestPriorityQueue_2()
    {
        var priorityQueue = new PriorityQueue();

        try
        {
            priorityQueue.Dequeue();
            Assert.Fail("Exception should have been thrown.");
        }
        catch (InvalidOperationException e)
        {
            Assert.AreEqual("The queue is empty.", e.Message);
        }

        priorityQueue.Enqueue("A", 1);
        Assert.AreEqual("A", priorityQueue.Dequeue());

        try
        {
            priorityQueue.Dequeue();
            Assert.Fail("Exception should have been thrown.");
        }
        catch (InvalidOperationException e)
        {
            Assert.AreEqual("The queue is empty.", e.Message);
        }
    }

        [TestMethod]
    // Scenario: Enqueue A (3), B (3), C (3). Every item has the same priority. Dequeue all three.
    // Expected Result: A, B, C (with all priorities equal, the queue should act like a normal FIFO queue)
    // Defect(s) Found: Expected A, actual B. The >= comparison made a later item win every tie, and the loop stopping early meant C was never checked, so B was picked first instead of A.
    public void TestPriorityQueue_3()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("A", 3);
        priorityQueue.Enqueue("B", 3);
        priorityQueue.Enqueue("C", 3);

        Assert.AreEqual("A", priorityQueue.Dequeue());
        Assert.AreEqual("B", priorityQueue.Dequeue());
        Assert.AreEqual("C", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Enqueue A (1), B (3). Dequeue once. Then enqueue C (2) and dequeue twice.
    // Expected Result: B, C, A (adding items between dequeues still gives highest priority first)
    // Defect(s) Found: Expected B, actual A. With only 2 items the loop (index < Count - 1) never ran, so the item at the front was always returned no matter its priority.
    public void TestPriorityQueue_4()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("A", 1);
        priorityQueue.Enqueue("B", 3);

        Assert.AreEqual("B", priorityQueue.Dequeue());

        priorityQueue.Enqueue("C", 2);

        Assert.AreEqual("C", priorityQueue.Dequeue());
        Assert.AreEqual("A", priorityQueue.Dequeue());
    }
}