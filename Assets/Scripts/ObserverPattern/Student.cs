using UnityEngine;

/// <summary>
/// 具体观察者角色.
/// </summary>
public class Student : StudentObserver {

    private string studentName;
    private Teacher subject;

    public void InitStudent(string name, Teacher subject)
    {
        this.studentName = name;
        this.subject = subject;
    }

    public override void UpdateSelf()
    {
        Debug.Log("学生:" + studentName + "老师安排的任务是:" + subject.TeacherState);
    }
}
