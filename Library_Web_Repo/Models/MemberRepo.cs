namespace Library_Web_Repo.Models
{
    public class MemberRepo : IMember
    {
        private readonly My_AppContext c;
        public MemberRepo(My_AppContext _c)
        {
            c = _c;
        }
        public List<Member> GetAllMembers()
        {
            return c.Members.ToList();
        } 
        public Member GetMemberById(int id)
        {
            return c.Members.Find(id);
        }
        public void AddMember(Member member)
        {
            c.Members.Add(member);
            c.SaveChanges();
        }
        public void UpdateMember(Member member)
        {
            c.Members.Update(member);
            c.SaveChanges();
        }
        public void DeleteMember(int id)
        {
            var res = c.Members.Find(id);
            if (res != null)
            {
                c.Members.Remove(res);
                c.SaveChanges();
            }
        }
    }
}
