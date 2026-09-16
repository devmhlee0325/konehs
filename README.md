# KoNEHS 결과지 출력 프로그램

## 프로젝트 소개

국민환경보건기초조사의 검사 데이터를 대상자별 결과지로 만드는 Windows 프로그램입니다. Excel 자료를 등록하고, 결과지 양식을 설정한 뒤 미리보기·인쇄·PDF 저장을 진행합니다.

검사 결과를 전달하는 담당자가 조사 기수와 대상자에 맞는 결과지를 준비하는 도구입니다. 양식에 표시할 항목과 문구를 설정하고, 입력 자료를 기준으로 개인별 결과지를 출력합니다.

## 개발환경

| 구분 | 내용 |
|---|---|
| 운영체제 | Windows |
| 개발·빌드 | Visual Studio / MSBuild, .NET Framework 4.7.2 |
| 화면·보고서 | DevExpress 21.2, GrapeCity/FarPoint Spread, ComponentOne 참조 |
| 별도 준비 | SQLite DB, 결과지 기준 정보, Excel 자료. KoNEHS.Tests는 별도 콘솔 테스트 프로젝트 |

## 기술스택

| 구분 | 내용 |
|---|---|
| 화면·자료 입력 | C# WinForms, Spread, Open XML |
| 결과지·차트 | DevExpress XtraReports, XtraCharts |
| 저장 | SQLite |
| 검증 | 연령 구분·단위·참고값을 확인하는 콘솔 테스트 |

## 주요기능

- 필요한 항목을 선택해 입력 양식을 만들고 Excel 검사 자료를 불러옵니다.
- 결과지에 표시할 물질·측정항목·안내 문구를 설정합니다.
- 대상자와 연령 구분에 맞는 결과지와 참고값을 확인합니다.
- 대상자를 검색해 결과지를 출력하고 항목별 기초통계를 조회합니다.

### 화면

검사 자료 등록

![검사 자료 등록](docs/source.png)

결과지 양식과 항목 설정

![결과지 양식과 항목 설정](docs/form.png)

대상자별 결과 조회와 PDF 저장

![대상자별 결과 조회와 PDF 저장](docs/output-list.png)

<details>
<summary>화면 더 보기</summary>

![자료 입력 양식](docs/form-download.png)

![K-HBM 결과지 서식](docs/khbm-form.png)

![K-HBM 메인](docs/khbm-main.png)

![K-HBM 결과 확인](docs/khbm-output.png)

![메인 화면](docs/main.png)

</details>

## 아키텍처

자료 등록, 서식 설정, 결과 출력, 기초통계 화면으로 나뉘며 공통 SQL과 보고서 템플릿을 사용합니다. 대상자 구분과 측정항목에 맞는 값을 조회해 화면과 결과지에 반영합니다. K-HBM 화면도 자료로 보관하지만, 이 저장소의 프로그램 소스는 KoNEHS입니다.

```mermaid
flowchart LR
    X["Excel 검사 자료"] --> I["자료 등록 · 확인"]
    I --> D[("SQLite")]
    F["측정항목 · 결과지 서식"] --> D
    D --> Q["대상자별 결과 조회"]
    Q --> R["XtraReports 템플릿"]
    R --> O["미리보기 · 인쇄 · PDF"]
    D --> S["기초통계"]
```

| 구분 | 내용 |
|---|---|
| `KoNEHS/1_AddSource` | 검사 자료 등록 |
| `KoNEHS/2_SetReport` | 결과지 항목·양식 관리 |
| `KoNEHS/Models/SQL.cs` | 결과지 조회에 사용하는 SQL |
| `KoNEHS/Report` | 출력 템플릿 |
| `KoNEHS.Tests/Program.cs` | 연령 경계·빈 값·참고값 관련 테스트 |

## 앞으로의 과제

코드와 보관 자료를 검토하며 정리한 개선 과제입니다.

- 조사 기수와 연령군별 기대 결과지를 샘플로 보관해 단위·참고값·문구를 함께 비교합니다.
- 빈 측정값과 0을 구분하는 규칙을 자료 등록부터 PDF 출력까지 일관되게 검증합니다.
- 대상자가 많은 자료에서 출력 시간과 실패 건 재처리 방법을 점검합니다.

저장소에 포함된 소스와 실행 준비 범위는 [소스 보관 안내](SOURCE-NOTES.md)에 정리했습니다.
