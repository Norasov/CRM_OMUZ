namespace Application.Common;

public static class EmailTemplates
{
    public static (string Subject, string Body) Welcome(string fullName, string userName, string role, string loginUrl) => (
        "Хуш омадед ба Education CRM",
        $"""
        Салом, {fullName}!

        Барои шумо дар Education CRM ҳисоб сохта шуд.

        Логин: {userName}
        Нақш: {role}

        Паролро аз администратор гиред. Агар фаромӯш кунед — дар саҳифаи воридшавӣ
        «Паролро фаромӯш кардам»-ро пахш кунед.

        Ворид шудан: {loginUrl}

        — Education CRM
        """);

    public static (string Subject, string Body) ResetPassword(string fullName, string resetLink) => (
        "Барқарор кардани парол — Education CRM",
        $"""
        Салом, {fullName}!

        Барои иваз кардани парол ин линкро кушоед (линк як маротиба кор мекунад):
        {resetLink}

        Агар шумо инро нахоста бошед — ин мактубро сарфи назар кунед.

        — Education CRM
        """);
}
